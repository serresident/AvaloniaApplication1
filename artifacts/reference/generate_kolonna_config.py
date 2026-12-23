#!/usr/bin/env python3
"""Generate a portable SCADA runtime project from the native Kolonna 23B HMI."""
from __future__ import annotations

import json
import math
import re
import uuid
import xml.etree.ElementTree as ET
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
REF = ROOT / "artifacts" / "reference"
SOURCE = REF / "Kolonna23b.HMI.Avalonia" / "Views" / "MnemonicView.axaml"
MAP = REF / "kolonna_map.json"
OUTPUT = ROOT / "AvaloniaApplication1" / "config_kolonna23b.json"
CONN = "plc_kolonna23b"
NAMESPACE = "urn:kolonna23b-runtime"
# Native Shell places the Canvas at (6, 92); runtime workspace starts at (10, 50).
NATIVE_CANVAS_OFFSET_X = -4
NATIVE_CANVAS_OFFSET_Y = 42
VESSEL_TUBES = {"WPF_Tube_2", "WPF_Tube_5", "WPF_Tube_6", "WPF_Tube_7", "WPF_Tube_37", "WPF_Tube_38", "WPF_Tube_46"}


def local(tag: str) -> str:
    return tag.rsplit("}", 1)[-1]


def number(el: ET.Element, name: str, default: float = 0.0) -> float:
    try:
        return float(el.attrib.get(name, default))
    except (TypeError, ValueError):
        return default


def binding(value: str | None) -> str | None:
    if not value:
        return None
    match = re.search(r"PD\.([A-Za-z0-9_]+)", value)
    return match.group(1) if match else None


def descendant_binding(el: ET.Element, attribute: str) -> str | None:
    for node in el.iter():
        if attribute in node.attrib:
            result = binding(node.attrib[attribute])
            if result:
                return result
    return None


def stable_id(key: str) -> str:
    return str(uuid.uuid5(uuid.NAMESPACE_URL, f"{NAMESPACE}:{key}"))


map_data = json.loads(MAP.read_text(encoding="utf-8"))
tags_by_name: dict[str, dict] = {}
for group, prefix in (("coils", "00001"), ("holding_registers", "40001")):
    for item in map_data[group]:
        data_type = {"bool": "Bool", "Single": "Float32", "float": "Float32", "UInt32": "UInt32"}[item["type"]]
        address = int(prefix) + item["address"]
        name = item["name"]
        tags_by_name[name] = {
            "TagId": name,
            "Name": name,
            "ConnId": CONN,
            "Address": f"{address:05d}",
            "DataType": data_type,
            "ScaleA": 1,
            "ScaleB": 0,
            "Deadband": 0,
            "StaleTimeout": "00:00:05",
            "Description": f"Kolonna23b.HMI ProcessDataTcp; zero-based offset {item['address']}; {item['type']}",
            "Unit": None,
        }

assert len(tags_by_name) == 161, len(tags_by_name)


def source(name: str | None) -> dict:
    if not name:
        return {"TagId": None, "ConnId": "", "Address": "", "DataType": ""}
    tag = tags_by_name[name]
    return {"TagId": name, "ConnId": CONN, "Address": tag["Address"], "DataType": tag["DataType"]}


def position(el: ET.Element, default_width: float = 30, default_height: float = 20) -> dict:
    width = number(el, "Width", default_width)
    height = number(el, "Height", default_height)
    return {
        "Row": (number(el, "Canvas.Top") + NATIVE_CANVAS_OFFSET_Y) / 10,
        "Col": (number(el, "Canvas.Left") + NATIVE_CANVAS_OFFSET_X) / 10,
        "SizeX": max(1, math.ceil(width / 10)),
        "SizeY": max(1, math.ceil(height / 10)),
        "PixelWidth": width,
        "PixelHeight": height,
    }


def base(kind: str, title: str, key: str, pos: dict, tag: str | None = None,
         show_title: bool = False, show_border: bool = False) -> dict:
    return {
        "Id": stable_id(key),
        "Type": kind,
        "Title": title,
        "Source": source(tag),
        "Position": pos,
        "FontSize": 0,
        "AutoScaleText": True,
        "ShowTitle": show_title,
        "ShowBorder": show_border,
        "LabelPosition": "Default",
        "CompactMode": False,
        "GroupId": None,
    }


def value_display(el: ET.Element) -> dict:
    tag = binding(el.attrib.get("Value"))
    if not tag:
        raise ValueError(f"ValueBlock without PD.Value: {el.attrib.get('Name')}")
    precision = int(number(el, "Precision", 1))
    unit = el.attrib.get("Unit", "")
    fmt = "{0:F" + str(precision) + "}" + (f" {unit}" if unit else "")
    result = base("ValueDisplay", el.attrib.get("Caption", tag), el.attrib["Name"], position(el), tag,
                  show_title=True, show_border=True)
    result.update({
        "Format": fmt,
        "ValueColor": el.attrib.get("ValueColor", "#FF1565C0"),
        "ValueFontSize": 0,
        "LayoutMode": "NativeValueBlock",
        "Unit": unit,
        "StaticText": "",
    })
    return result


def static_text(el: ET.Element, text: str, tag: str | None = None) -> dict:
    clean = " ".join(text.split())
    width = number(el, "Width", max(30, len(clean) * 8))
    height = number(el, "Height", 22)
    result = base("ValueDisplay", "", el.attrib.get("Name", f"text_{len(widgets)}"), position(el, width, height), tag)
    result.update({
        "Format": "{0:N0} %" if tag else "{0}",
        "ValueColor": el.attrib.get("Foreground", "#FF263238"),
        "ValueFontSize": number(el, "FontSize", 14),
        "LayoutMode": "ValueOnly",
        "Unit": "%" if tag else "",
        "StaticText": "" if tag else clean,
    })
    return result


# Centre lines in the native Canvas coordinate space. The imported pump
# casing and rounded tank outlines have different port positions from Tube frames.
LOWER_PIPE_JOINTS = {
    "WPF_Tube_29": [(322, 866), (322, 906.5), (299, 906.5)],
    "WPF_Tube_31": [(612.5, 631), (612.5, 680)],
    "WPF_Tube_32": [(225.5, 786), (225.5, 811.5), (201, 811.5)],
    "WPF_Tube_33": [(77.5, 786), (77.5, 811.5), (205, 811.5)],
    "WPF_Tube_48": [(169, 879), (169, 906.5), (228, 906.5)],
    "WPF_Tube_49": [(77.5, 786), (77.5, 811.5), (205, 811.5)],
    "WPF_Tube_50": [(169, 811), (169, 881)],
    "WPF_Tube_51": [(322, 433), (322, 867)],
    "WPF_Tube_53": [(755, 840), (755, 875.5), (730, 875.5)],
    "WPF_Tube_54": [(603, 895), (603, 921.5), (625, 921.5)],
    "WPF_Tube_55": [(838, 884), (838, 921.5), (813, 921.5)],
    "WPF_Tube_56": [(624, 921.5), (742, 921.5)],
    "WPF_Tube_57": [(603, 822), (603, 897)],
    "WPF_Tube_58": [(602, 875.5), (659, 875.5)],
    "WPF_Tube_59": [(838, 757), (838, 885)],
    "WPF_Tube_60": [(755, 771), (755, 757), (770, 757)],
    "WPF_Tube_61": [(755, 770), (755, 842)],
    "WPF_Tube_62": [(769, 757), (970, 757)],
}


def pipe(el: ET.Element) -> dict:
    w, h = number(el, "Width", 20) / 10, number(el, "Height", 20) / 10
    design = el.attrib.get("Design", "Horizontal")
    rotation = int(number(el, "RotateAngle")) % 360
    if design == "Vertical":
        points = [(w / 2, 0), (w / 2, h)]
        thickness = number(el, "Width", 10)
    elif design == "Arc90":
        inset = 0.85
        corners = {
            0: [(0, inset), (w - inset, inset), (w - inset, h)],
            90: [(w - inset, 0), (w - inset, h - inset), (0, h - inset)],
            180: [(inset, 0), (inset, h - inset), (w, h - inset)],
            270: [(inset, h), (inset, inset), (w, inset)],
        }
        points = corners.get(rotation, corners[0])
        thickness = 17
    else:
        points = [(0, h / 2), (w, h / 2)]
        thickness = number(el, "Height", 10)
    # Runtime pipe points have an implicit half-cell offset on each axis.
    points = [(x - 0.5, y - 0.5) for x, y in points]
    flanges = el.attrib.get("FlangeLayout", "None")
    pos = position(el, 20, 20)
    if joints := LOWER_PIPE_JOINTS.get(el.attrib["Name"]):
        left = min(x for x, _ in joints)
        top = min(y for _, y in joints)
        w = (max(x for x, _ in joints) - left) / 10
        h = (max(y for _, y in joints) - top) / 10
        pos.update({
            "Col": (left + NATIVE_CANVAS_OFFSET_X) / 10,
            "Row": (top + NATIVE_CANVAS_OFFSET_Y) / 10,
            "PixelWidth": max(10, w * 10),
            "PixelHeight": max(10, h * 10),
        })
        points = [((x - left) / 10 - 0.5, (y - top) / 10 - 0.5) for x, y in joints]
    pos["SizeX"] = max(1, math.ceil(w))
    pos["SizeY"] = max(1, math.ceil(h))
    result = base("Pipe", "", el.attrib["Name"], pos)
    result.update({
        "PipePoints": ";".join(f"{px:g},{py:g}" for px, py in points),
        "ActiveColor": "#FF067DB0",
        "InactiveColor": "#FF8A9BAD",
        "ShowFlanges": flanges != "None",
        "Thickness": max(2, round(thickness * 0.65, 1)),
        "StartFitting": "Flange" if flanges in ("Begin", "Both") else "None",
        "EndFitting": "Flange" if flanges in ("End", "Both") else "None",
    })
    if design == "Arc90":
        result["BendRadius"] = 12
    return result


def element_text(el: ET.Element) -> str:
    if local(el.tag) == "LineBreak":
        return "\n" + (el.tail or "")
    return el.attrib.get("Text", "") + (el.text or "") + "".join(element_text(child) for child in el) + (el.tail or "")


def clean_text(el: ET.Element) -> str:
    return "\n".join(line for line in (" ".join(part.split()) for part in element_text(el).splitlines()) if line)


def state_panel(el: ET.Element, text: str = "", default_width: float = 30, default_height: float = 20) -> dict:
    tag = descendant_binding(el, "IsVisible")
    is_frame = local(el.tag) == "Frame"
    border_color = next((n.attrib["AuxiliaryColor1"] for n in el.iter() if "AuxiliaryColor1" in n.attrib), "#FF000000")
    result = base("StatePanel", "", el.attrib["Name"], position(el, default_width, default_height), tag)
    result.update({
        "Fill": "#00FFFFFF" if is_frame else "#99E0E3EC" if text else el.attrib.get("Background", "#2A579A"),
        "BorderColor": border_color if is_frame else el.attrib.get("BorderBrush", "#00FFFFFF") if text else el.attrib.get("BorderBrush", "#FF000000"),
        "BorderThickness": 3 if is_frame else 0 if text else number(el, "BorderThickness", 1),
        "CornerRadius": number(el, "CornerRadius", 0),
        "VisibleWhen": True,
        "Text": text,
        "Foreground": el.attrib.get("Foreground", "#FF263238"),
        "TextFontSize": number(el, "FontSize", 12),
        "TextPadding": 2 if text else 0,
    })
    return result


def decorative_tank(el: ET.Element) -> dict:
    design = el.attrib.get("Design", "")
    rotation = number(el, "RotateAngle")
    style = "Funnel" if design == "PendingFunnelRoundRoof" else "Horizontal" if design == "Lying" else "CapBottom" if int(rotation) % 360 == 180 else "CapTop"
    result = base("Vessel", "", el.attrib["Name"], position(el, 52, 38))
    result.update({
        "VesselStyle": style, "Text": "", "TextColor": "#FF263238", "FontSize": 14,
        "Rotation": rotation if design == "Lying" else 0, "StartFitting": "None", "EndFitting": "None",
    })
    return result


def vessel_tube(el: ET.Element) -> dict:
    result = base("Vessel", "", el.attrib["Name"], position(el, 56, 162))
    text_element = next((n for n in el.iter() if local(n.tag) == "TextBlock"), None)
    flanges = el.attrib.get("FlangeLayout", "None")
    result.update({
        "VesselStyle": "Cylinder", "Text": clean_text(text_element) if text_element is not None else "",
        "TextColor": "#FF263238", "FontSize": 14, "Rotation": 0,
        "StartFitting": "Flange" if flanges in ("Begin", "Both") else "None",
        "EndFitting": "Flange" if flanges in ("End", "Both") else "None",
    })
    return result


def level_tank(el: ET.Element, parent: ET.Element) -> dict:
    tag = binding(el.attrib.get("CurrentValue"))
    name = el.attrib["Name"]
    result = base("Tank", tag or name, name, position(parent, 58, 120), tag, show_title=False)
    result.update({
        "Format": "{0:F1} %", "MinValue": 0, "MaxValue": 100,
        "AlarmHigh": 90, "AlarmLow": 10, "ShowAlarmMarkers": False,
        "ShowValue": False, "VesselStyle": "Circular" if local(parent.tag) == "Motor" else "Gauge",
        "FillColor": "#FF009CFF", "ValueColor": "#FF009CFF", "ValueFontSize": 10, "LabelInside": False,
    })
    return result


def valve(el: ET.Element) -> dict:
    feedback = descendant_binding(el, "FeedbackValue")
    mode = descendant_binding(el, "IsMan")
    command = descendant_binding(el, "Out")
    title = el.attrib.get("ToolTip.Tip", el.attrib["Name"]).split(":")[0]
    pos = position(el, 30, 40)
    # Reserve 14 px above the original bounds for the feedback readout.
    pos["Row"] = round(pos["Row"] - 1.3, 2)
    pos["PixelHeight"] += 14
    pos["SizeY"] = math.ceil(pos["PixelHeight"] / 10)
    result = base("Valve", title, el.attrib["Name"], pos, command)
    result.update({
        "UseNativeLayout": True, "ValveType": "Regulating", "ActiveColor": "#FF067DB0", "InactiveColor": "#FFB7C3D4",
        "FeedbackSource": source(feedback), "ClosedFeedbackSource": None,
        "IsVertical": False, "ActuatorType": "Diaphragm", "Rotation": 0,
        "AlarmDisabled": False, "Tolerance": 10, "ModeSource": source(mode),
        "ShowStatusText": False, "LabelOffset": 0,
    })
    return result


STATUS_MAP = [
    {"BitIndex": 0, "Text": "Состояние привода: работа / пауза", "Severity": "Normal", "CustomColorHex": ""},
    {"BitIndex": 1, "Text": "Состояние привода: толчковый режим", "Severity": "Normal", "CustomColorHex": ""},
    {"BitIndex": 2, "Text": "Реверс", "Severity": "Warning", "CustomColorHex": ""},
    {"BitIndex": 3, "Text": "Авария привода", "Severity": "Fault", "CustomColorHex": ""},
    {"BitIndex": 7, "Text": "Привод готов", "Severity": "Normal", "CustomColorHex": ""},
    {"BitIndex": 8, "Text": "Блокировка привода", "Severity": "Warning", "CustomColorHex": ""},
    {"BitIndex": 13, "Text": "Питание привода в норме", "Severity": "Normal", "CustomColorHex": ""},
]


def pump(el: ET.Element) -> dict:
    behavior = next((n for n in el.iter() if "DriveStatus" in n.attrib), None)
    if behavior is None:
        raise ValueError("Pump behavior not found")
    drive = binding(behavior.attrib["DriveStatus"])
    key = el.attrib.get("Name") or f"pump_{drive}"
    suffix = drive.split("_")[-1]
    title = {"18g": "Н-18г", "9b": "Н-9в", "9g": "Н-9г"}.get(suffix, f"Н-{suffix}")
    pump_position = position(el, 79, 63)
    # Reserve an in-bounds telemetry band above the 79x63 pump body. Drawing it at
    # negative Y is clipped by the Button/ContentPresenter used by the runtime.
    pump_position["Row"] -= 3.3
    pump_position["SizeY"] = math.ceil(96 / 10)
    pump_position["PixelHeight"] = 96
    result = base("Pump", title, key, pump_position, binding(behavior.attrib["Dout"]), show_title=False)
    result.update({
        "ActiveColor": "#FF0073CF", "InactiveColor": "#FFB7C3D4",
        "ControlWindowWidth": 420, "ControlWindowHeight": 640, "ShowStatusText": False,
        "DisplayStyle": "NativeHorizontal", "ControlMode": "CombinedVfd", "ModeSource": source(binding(behavior.attrib["IsMan"])),
        "FeedbackSource": None, "SetpointSource": source(binding(behavior.attrib["Out"])),
        "FrequencyFeedbackSource": source(binding(behavior.attrib["CurrentFreq"])),
        "CurrentFeedbackSource": source(binding(behavior.attrib["CurrentAmps"])),
        "StatusWordSource": source(drive), "FrequencyUnit": "Гц", "MinFrequency": 0,
        "MaxFrequency": number(behavior, "MaxValue", 50), "Rotation": 0, "StatusWordMap": STATUS_MAP,
    })
    return result


def child_value(title: str, tag: str, row: int, col: int, unit: str = "°C") -> dict:
    result = base("ValueDisplay", title, f"child_{title}_{tag}", {"Row": row, "Col": col, "SizeX": 4, "SizeY": 2}, tag,
                  show_title=True, show_border=True)
    result.update({"Format": "{0:F1} " + unit, "ValueColor": "#FF00AAFF", "ValueFontSize": 0,
                   "LayoutMode": "Vertical", "Unit": unit, "StaticText": ""})
    return result


def child_set(title: str, tag: str, row: int, col: int, minimum: float = 0, maximum: float = 200,
              fmt: str = "{0:F1}") -> dict:
    result = base("SetValue", title, f"child_set_{tag}", {"Row": row, "Col": col, "SizeX": 4, "SizeY": 2}, tag,
                  show_title=True, show_border=True)
    result.update({"Format": fmt, "MinValue": minimum, "MaxValue": maximum, "ValueColor": "#FF00FFCC",
                   "ValueFontSize": 0, "Unit": "", "LayoutMode": "Vertical"})
    return result


def child_button(title: str, tag: str, row: int, col: int, mode: str = "Toggle") -> dict:
    result = base("CommandButton", title, f"child_button_{tag}", {"Row": row, "Col": col, "SizeX": 4, "SizeY": 2}, tag,
                  show_title=True, show_border=True)
    result.update({"ButtonMode": mode, "LabelOn": "ВКЛ" if mode != "Momentary" else "СБРОС",
                   "LabelOff": "ВЫКЛ" if mode != "Momentary" else "СБРОС", "ColorOn": "#FF168B52",
                   "ColorOff": "#FF9E2A2B", "ShowIconOnly": False, "Icon": "", "CornerRadius": 6,
                   "SwitchStyle": "Pill", "Orientation": "Horizontal", "RequireConfirmation": False})
    return result


def regulator(el: ET.Element, kind: str) -> dict:
    titles = {"cube": "Авт. рег-е Т.куб.", "top": "ПИД рег.\nкл.TV23Б", "feed": "АВТ. подд-е\nТ.пит колонны"}
    text_element = next((n for n in el.iter() if local(n.tag) == "TextBlock"), None)
    title = clean_text(text_element) if text_element is not None else titles[kind]
    auto_tag = {"cube": "xCubeAutoStart", "top": "xTopAutoStart", "feed": "xFeed_Enable"}[kind]
    active_color = {"cube": "#FF1E90FF", "top": "#FF0A56A0", "feed": "#FF1E40FF"}[kind]
    result = base("ContainerButton", title, f"regulator_{kind}", position(el), auto_tag, show_border=False)
    if kind == "cube":
        children = [
            child_value("Т куб", "AI_T2_Temp_Cube", 0, 0), child_value("Т насадки", "AI_T3_Temp_Packing", 0, 4),
            child_value("Т низа", "AI_T4_Temp_BotCol", 0, 8),
            child_set("Датчик: 0—куб, 1—насадка, 2—низ", "iSourceSelect", 2, 0, 0, 2, "{0:F0}"),
            child_set("Уставка температуры, °C", "rCubeTempSetpoint", 2, 4),
            child_set("Кипятильник: 1—23Е, 2—23Е1, 3—оба", "iCubeModeSelect", 2, 8, 1, 3, "{0:F0}"),
            child_button("Автоматическое регулирование", "xCubeAutoStart", 4, 0),
            child_button("Сброс ПИД и аварий", "xCubeResetAlarms", 4, 4, "Momentary"),
            child_value("Авария куба (1 — активна)", "bCubeAlarmActive", 4, 8, ""),
        ]
    elif kind == "top":
        children = [
            child_value("Т верха", "AI_T6_Temp_TopCol", 0, 0), child_value("Т флегмы", "AI_T8_Temp_RefluxOut", 0, 4),
            child_value("Расход флегмы", "AI_F3_Flow_Reflux", 0, 8, "м³/ч"),
            child_set("Источник: 0—Т верха, 1—Т флегмы, 2—расход", "iSourceSelect_PID_TOP", 2, 0, 0, 2, "{0:F0}"),
            child_set("Уставка регулятора", "rTopTempSetpoint", 2, 4),
            child_button("Автоматическое регулирование", "xTopAutoStart", 2, 8),
            child_button("Сброс ПИД", "xResetAlarmsTop", 4, 0, "Momentary"),
        ]
    else:
        children = [
            child_value("Температура питания", "AI_T5_Temp_FeedCol", 0, 0),
            child_set("Уставка температуры, °C", "rFeed_TempSet", 0, 4),
            child_button("Автоматическое регулирование", "xFeed_Enable", 0, 8),
            child_button("Сброс ПИД", "xFeed_ResetPID", 2, 0, "Momentary"),
        ]
    result.update({"CellSize": 70, "ZoomScale": 1.0, "Children": children,
                   "DisplayStyle": "NativeRegulator", "Background": "#FFB7C3D4",
                   "ActiveBackground": active_color, "Foreground": "#FF000000"})
    return result


def arrow(el: ET.Element) -> dict:
    w, h = max(1, number(el, "Width", 20) / 10), max(1, number(el, "Height", 10) / 10)
    rotation = int(number(el, "RotateAngle")) % 360
    if el.attrib.get("Design") == "ArrowVertical":
        points = f"{w / 2:g},{h:g};{w / 2:g},0" if rotation == 180 else f"{w / 2:g},0;{w / 2:g},{h:g}"
    else:
        points = f"{w:g},{h / 2:g};0,{h / 2:g}" if rotation == 180 else f"0,{h / 2:g};{w:g},{h / 2:g}"
    result = base("Pipe", "", el.attrib["Name"], position(el, 20, 10))
    result.update({"PipePoints": points, "ActiveColor": "#FF37474F", "InactiveColor": "#FF37474F",
                   "ShowFlanges": False, "Thickness": 2, "StartFitting": "None", "EndFitting": "Arrow"})
    return result


tree = ET.parse(SOURCE)
root = tree.getroot()
canvas = next(el for el in root.iter() if local(el.tag) == "Canvas")
parents = {child: parent for parent in root.iter() for child in parent}
regulators = {"WPF_Tube_64": "cube", "WPF_Tube_65": "top", "WPF_Tube_66": "feed"}
widgets: list[dict] = []
for el in list(canvas):
    kind = local(el.tag)
    name = el.attrib.get("Name", el.attrib.get("x:Name", ""))
    if kind == "Border":
        widgets.append(state_panel(el))
    elif kind == "ValueBlock":
        widgets.append(value_display(el))
    elif kind == "TextBlock":
        text = " ".join((el.attrib.get("Text", "") + " " + "".join(el.itertext())).split())
        if name == "TextBlock_3":
            widgets.append(static_text(el, "", "AI_L6_Level_Cube"))
        elif name == "TextBlock_18":
            # The runtime value template needs room for its internal vertical padding.
            el.set("Height", "22")
            el.set("Canvas.Top", "119")
            widgets.append(static_text(el, clean_text(el)))
        elif name == "TextBlock_31":
            widgets.append(state_panel(el, clean_text(el), 455, 22))
        elif text and not text.startswith("{"):
            widgets.append(static_text(el, text))
    elif kind == "Tube":
        if name in regulators:
            widgets.append(regulator(el, regulators[name]))
        elif name in VESSEL_TUBES:
            widgets.append(vessel_tube(el))
        elif name != "WPF_Tube_63":  # Duplicate legacy cube regulator at the same coordinates.
            widgets.append(pipe(el))
    elif kind == "Tank":
        widgets.append(decorative_tank(el))
    elif kind == "Valve":
        widgets.append(valve(el))
    elif kind == "Pump":
        widgets.append(pump(el))
    elif kind == "Arrow":
        widgets.append(arrow(el))
    elif kind in ("Motor", "Frame"):
        indicator = next((n for n in el.iter() if local(n.tag) == "HVLevelIndicator"), None)
        if indicator is not None:
            widgets.append(level_tank(indicator, el))
        elif name == "WPF_Frame_1":
            widgets.append(state_panel(el))

all_widgets = list(widgets)
for container in (w for w in widgets if w["Type"] == "ContainerButton"):
    all_widgets.extend(container["Children"])
ids = [w["Id"] for w in all_widgets]
assert len(ids) == len(set(ids)), "Duplicate widget IDs"
for widget in all_widgets:
    for field, value in widget.items():
        if field == "Source" or field.endswith("Source"):
            if isinstance(value, dict) and value.get("Address"):
                tag = tags_by_name.get(value.get("TagId"))
                assert tag is not None, f"Unknown source in {widget['Title']}: {value}"
                assert value["Address"] == tag["Address"] and value["DataType"] == tag["DataType"]
assert sum(w["Type"] == "ValueDisplay" and bool(w["Source"]["Address"]) for w in widgets) == 29
assert sum(w["Type"] == "Pump" for w in widgets) == 3
assert sum(w["Type"] == "Valve" for w in widgets) == 4
assert sum(w["Type"] == "ContainerButton" for w in widgets) == 3
assert sum(w["Type"] == "StatePanel" for w in widgets) == 3
assert sum(w["Type"] == "Vessel" for w in widgets) == 19
assert sum(w["Type"] == "Tank" for w in widgets) == 8
assert sum(w["Type"] == "Pipe" for w in widgets) == 66
assert len(widgets) == 155

config = {
    "SchemaVersion": 2,
    "Theme": "Light",
    "Project": {
        "Name": "Колонна 23Б — HMI",
        "Version": "1.0.0",
        "IsCompactMode": False,
        "Theme": "Light",
        "StartupView": "Mimic",
        "WindowWidth": 1805,
        "WindowHeight": 1121,
        "PipingPresets": {"DefaultPipeThickness": 12, "DefaultValveSize": 4,
                          "StandardPipeThicknesses": [4, 8, 12, 16], "StandardValveSizes": [2, 3, 4, 6]},
    },
    "Security": {"RequirePasswordForDesignMode": False, "DesignModePassword": "1234"},
    "Connections": [{"Id": CONN, "Type": "ModbusTCP", "Host": "192.168.140.77", "Port": 502,
                     "PollIntervalMs": 250, "ByteOrder": "CDAB", "SlaveId": 1}],
    "Tags": list(tags_by_name.values()),
    "BridgeRules": [],
    "Dashboard": {"CellSize": 40, "ZoomScale": 1.0, "Widgets": []},
    "Mimic": {"CellSize": 10, "ZoomScale": 1.0, "Widgets": widgets},
    "PipingPresets": {"DefaultPipeThickness": 12, "DefaultValveSize": 4,
                      "StandardPipeThicknesses": [4, 8, 12, 16], "StandardValveSizes": [2, 3, 4, 6]},
}
OUTPUT.write_text(json.dumps(config, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")
print(f"Generated {OUTPUT}")
print(f"Tags: {len(config['Tags'])}; mimic widgets: {len(widgets)}")
for kind in ("ValueDisplay", "Pipe", "Vessel", "Tank", "Pump", "Valve", "ContainerButton", "StatePanel"):
    print(f"  {kind}: {sum(w['Type'] == kind for w in widgets)}")
