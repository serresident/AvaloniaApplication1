using AvaloniaApplication1.ViewModels.Core;
using System;
using System.Collections.Generic;
using AvaloniaApplication1.Models.Config;
using AvaloniaApplication1.Services;
using AvaloniaApplication1.Services.Piping;
using CommunityToolkit.Mvvm.ComponentModel;
using Avalonia.Threading;
using Avalonia;
using Avalonia.Media;

namespace AvaloniaApplication1.ViewModels.Widgets
{
    public partial class PipeWidgetViewModel : WidgetViewModelBase
    {
        public PipeConfig TypedConfig => (PipeConfig)OriginalConfig;

        [ObservableProperty]
        private string _currentColor = "#555555";

        [ObservableProperty]
        private bool _isActive;

        [ObservableProperty]
        private bool _isEditingVertices;

        [CommunityToolkit.Mvvm.Input.RelayCommand]
        private void ToggleEditingVertices()
        {
            IsEditingVertices = !IsEditingVertices;
        }

        public bool IsSuppressingNormalization { get; set; }

        public string PipePoints
        {
            get => TypedConfig.PipePoints;
            set
            {
                if (TypedConfig.PipePoints != value)
                {
                    TypedConfig.PipePoints = value;
                    OnPropertyChanged(nameof(PipePoints));
                    NormalizePointsAndSize();
                }
            }
        }

        public double BendRadius => TypedConfig.BendRadius;

        public double Thickness
        {
            get => TypedConfig.Thickness == 0 ? 12.0 : TypedConfig.Thickness;
            set
            {
                if (TypedConfig.Thickness != value)
                {
                    TypedConfig.Thickness = value;
                    OnPropertyChanged(nameof(Thickness));
                }
            }
        }

        public string StartFitting
        {
            get => string.IsNullOrEmpty(TypedConfig.StartFitting) ? "None" : TypedConfig.StartFitting;
            set
            {
                if (TypedConfig.StartFitting != value)
                {
                    TypedConfig.StartFitting = value;
                    OnPropertyChanged(nameof(StartFitting));
                }
            }
        }

        public string EndFitting
        {
            get => string.IsNullOrEmpty(TypedConfig.EndFitting) ? "None" : TypedConfig.EndFitting;
            set
            {
                if (TypedConfig.EndFitting != value)
                {
                    TypedConfig.EndFitting = value;
                    OnPropertyChanged(nameof(EndFitting));
                }
            }
        }

        public Color ActiveColor
        {
            get
            {
                string colorStr = string.IsNullOrEmpty(TypedConfig.ActiveColor) ? "#00FFCC" : TypedConfig.ActiveColor;
                return Color.TryParse(colorStr, out var c) ? c : Colors.DodgerBlue;
            }
            set
            {
                string colorStr = value.ToString();
                if (TypedConfig.ActiveColor != colorStr)
                {
                    TypedConfig.ActiveColor = colorStr;
                    OnPropertyChanged(nameof(ActiveColor));
                    UpdateState();
                }
            }
        }

        public Color InactiveColor
        {
            get
            {
                string colorStr = string.IsNullOrEmpty(TypedConfig.InactiveColor) ? "#555555" : TypedConfig.InactiveColor;
                return Color.TryParse(colorStr, out var c) ? c : Colors.Gray;
            }
            set
            {
                string colorStr = value.ToString();
                if (TypedConfig.InactiveColor != colorStr)
                {
                    TypedConfig.InactiveColor = colorStr;
                    OnPropertyChanged(nameof(InactiveColor));
                    UpdateState();
                }
            }
        }

        public bool ShowFlanges
        {
            get => TypedConfig.ShowFlanges;
            set
            {
                if (TypedConfig.ShowFlanges != value)
                {
                    TypedConfig.ShowFlanges = value;
                    OnPropertyChanged(nameof(ShowFlanges));
                }
            }
        }

        public List<PipeWidgetViewModel> ConnectedPipes { get; } = new();

        public PipeWidgetViewModel(PipeConfig config, IDataCoreService dataService, IProjectContextService projectContext) 
            : base(config, dataService, projectContext)
        {
            NormalizePointsAndSize();
            UpdateState();
        }

        protected override void OnTagValueUpdated(object newValue)
        {
            UpdateState();
        }

        private List<Point>? _cachedAbsolutePoints;
        private string? _cachedPointsText;
        private double _cachedCol;
        private double _cachedRow;

        public List<Point> GetAbsoluteGridPoints()
        {
            if (_cachedAbsolutePoints != null &&
                string.Equals(_cachedPointsText, PipePoints, StringComparison.Ordinal) &&
                _cachedCol == Col && _cachedRow == Row)
            {
                // Callers edit the returned vertices while dragging. Never expose the cache itself.
                return new List<Point>(_cachedAbsolutePoints);
            }

            var relativePoints = PipePointsSerializer.Parse(PipePoints);
            _cachedAbsolutePoints = new List<Point>(relativePoints.Count);
            foreach (var point in relativePoints)
            {
                _cachedAbsolutePoints.Add(new Point(Col + point.X, Row + point.Y));
            }

            _cachedPointsText = PipePoints;
            _cachedCol = Col;
            _cachedRow = Row;
            return new List<Point>(_cachedAbsolutePoints);
        }

        public void UpdateNetworkState(bool state)
        {
            var visited = new HashSet<PipeWidgetViewModel>();
            SetActiveStateFromNetwork(state, visited);
        }

        public void SetActiveStateFromNetwork(bool active, HashSet<PipeWidgetViewModel> visited)
        {
            if (visited.Contains(this)) return;
            visited.Add(this);

            IsActive = active;
            CurrentColor = IsActive ? ActiveColor.ToString() : InactiveColor.ToString();

            foreach (var neighbor in ConnectedPipes)
            {
                neighbor.SetActiveStateFromNetwork(active, visited);
            }
        }

        public void TriggerInitialUpdate()
        {
            UpdateState();
        }

        private void UpdateState()
        {
            if (Source == null || string.IsNullOrEmpty(Source.Address))
            {
                if (ConnectedPipes.Count == 0)
                {
                    CurrentColor = InactiveColor.ToString();
                    IsActive = false;
                }
                return;
            }

            var val = DataService.GetCurrentValue(Source.ConnId, Source.Address);
            bool active = false;
            if (val != null)
            {
                active = TagValueConverter.ToBool(val);
            }

            UpdateNetworkState(active);
        }

        private bool _isNormalizing;

        public void NormalizePointsAndSize()
        {
            if (_isNormalizing || IsSuppressingNormalization) return;
            
            var points = GetAbsoluteGridPoints();
            if (points.Count < 2) return;

            _isNormalizing = true;
            try
            {
                double minX = points[0].X;
                double maxX = points[0].X;
                double minY = points[0].Y;
                double maxY = points[0].Y;
                for (int i = 1; i < points.Count; i++)
                {
                    minX = Math.Min(minX, points[i].X);
                    maxX = Math.Max(maxX, points[i].X);
                    minY = Math.Min(minY, points[i].Y);
                    maxY = Math.Max(maxY, points[i].Y);
                }

                int newCol = (int)Math.Floor(minX);
                int newRow = (int)Math.Floor(minY);
                int newSizeX = Math.Max(1, (int)Math.Ceiling(maxX - newCol));
                int newSizeY = Math.Max(1, (int)Math.Ceiling(maxY - newRow));

                string newPipePoints = PipePointsSerializer.Format(points, -newCol, -newRow);

                if (Col != newCol) { Col = newCol; OriginalConfig.Position.Col = newCol; }
                if (Row != newRow) { Row = newRow; OriginalConfig.Position.Row = newRow; }
                if (SizeX != newSizeX) { SizeX = newSizeX; OriginalConfig.Position.SizeX = newSizeX; }
                if (SizeY != newSizeY) { SizeY = newSizeY; OriginalConfig.Position.SizeY = newSizeY; }

                if (TypedConfig.PipePoints != newPipePoints)
                {
                    TypedConfig.PipePoints = newPipePoints;
                    OnPropertyChanged(nameof(PipePoints));
                }
            }
            finally
            {
                _isNormalizing = false;
            }
        }

        public override void UpdateFromConfig(WidgetConfig newConfig)
        {
            base.UpdateFromConfig(newConfig);
            if (newConfig is PipeConfig pipeConfig)
            {
                PipePoints = pipeConfig.PipePoints;
                Thickness = pipeConfig.Thickness;
                TypedConfig.BendRadius = pipeConfig.BendRadius;
                OnPropertyChanged(nameof(BendRadius));
                StartFitting = pipeConfig.StartFitting;
                EndFitting = pipeConfig.EndFitting;
                TypedConfig.ShowFlanges = pipeConfig.ShowFlanges;
                TypedConfig.ActiveColor = pipeConfig.ActiveColor;
                TypedConfig.InactiveColor = pipeConfig.InactiveColor;
                OnPropertyChanged(nameof(PipePoints));
                OnPropertyChanged(nameof(Thickness));
                OnPropertyChanged(nameof(StartFitting));
                OnPropertyChanged(nameof(EndFitting));
                OnPropertyChanged(nameof(ActiveColor));
                OnPropertyChanged(nameof(InactiveColor));
                OnPropertyChanged(nameof(ShowFlanges));
            }
        }

        public override void Dispose()
        {
            base.Dispose();
        }
    }
}
