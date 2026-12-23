#!/usr/bin/env python3
"""Generate per-skin BingImage.xml layouts for all selectable 1.39 skins.

Uses the same control contract as Skins/Generic/BingImage.xml, scaled to each
skin's reference resolution. Existing hand-tuned layouts (Apollo, Backdrop,
Titan) are not touched; skins that already ship their own BingImage.xml are
installed NeverOverwrite.
"""
import json
import pathlib

ROOT = pathlib.Path(__file__).resolve().parent.parent
MATRIX = pathlib.Path(r"C:\OpenCode\mp-tools\audit\skin_plugin_matrix.json")
SKINS = ROOT / "Skins"
KEEP = {"Apollo", "Backdrop", "Titan"}

TEMPLATE = """<window>
  <!--Bing Image {skin} ({W}x{H})-->
  <id>3356</id>
  <defaultcontrol>3</defaultcontrol>
  <allowoverlay>yes</allowoverlay>
  <controls>
    <control>
      <description>background</description>
      <type>image</type>
      <id>0</id>
      <posX>0</posX>
      <posY>0</posY>
      <width>{W}</width>
      <height>{H}</height>
      <texture>BingImage_panel.png</texture>
    </control>
    <control>
      <description>Bing image</description>
      <type>image</type>
      <id>3</id>
      <posX>0</posX>
      <posY>0</posY>
      <width>{W}</width>
      <height>{H}</height>
      <keepaspectratio>yes</keepaspectratio>
    </control>
    <control>
      <description>info background</description>
      <type>image</type>
      <id>6</id>
      <posX>{panel_x}</posX>
      <posY>{panel_y}</posY>
      <width>{panel_w}</width>
      <height>{panel_h}</height>
      <texture>BingImage_panel.png</texture>
      <colordiffuse>90ffffff</colordiffuse>
      <visible>no</visible>
    </control>
    <control>
      <description>title</description>
      <type>textbox</type>
      <id>4</id>
      <posX>{text_x}</posX>
      <posY>{title_y}</posY>
      <width>{text_w}</width>
      <height>{title_h}</height>
      <font>font12</font>
      <textcolor>ffffffff</textcolor>
      <align>left</align>
      <visible>no</visible>
    </control>
    <control>
      <description>copyright and hint</description>
      <type>textboxscrollup</type>
      <id>5</id>
      <posX>{text_x}</posX>
      <posY>{copyright_y}</posY>
      <width>{text_w}</width>
      <height>{copyright_h}</height>
      <font>font12</font>
      <textcolor>ffdddddd</textcolor>
      <align>left</align>
      <scrollStartDelaySec>10</scrollStartDelaySec>
      <visible>no</visible>
    </control>
    <control>
      <description>status</description>
      <type>label</type>
      <id>7</id>
      <posX>{text_x}</posX>
      <posY>{status_y}</posY>
      <width>{text_w}</width>
      <height>{status_h}</height>
      <font>font12</font>
      <textcolor>ffcccccc</textcolor>
      <align>left</align>
      <label>-</label>
    </control>
    <control>
      <description>key hint</description>
      <type>label</type>
      <id>0</id>
      <posX>{text_x}</posX>
      <posY>{hint_y}</posY>
      <width>{text_w}</width>
      <height>{hint_h}</height>
      <font>font12</font>
      <textcolor>90ffffff</textcolor>
      <align>left</align>
      <label>INFO: title/copyright   REC: archive   MENU: region   LEFT/RIGHT: day</label>
    </control>
  </controls>
</window>
"""


def main():
    data = json.load(open(MATRIX, encoding="utf-8"))
    made = 0
    for item in data["skins"]:
        skin = item["skin"]
        if skin in KEEP:
            continue
        w, h = [int(x) for x in item["resolution"].split("x")]
        sx, sy = w / 1920.0, h / 1080.0
        r = lambda v, s: max(1, int(round(v * s)))
        body = TEMPLATE.format(
            skin=skin, W=w, H=h,
            panel_x=r(45, sx), panel_y=r(750, sy),
            panel_w=w - r(90, sx), panel_h=r(300, sy),
            text_x=r(75, sx), text_w=w - r(150, sx),
            title_y=r(770, sy), title_h=r(70, sy),
            copyright_y=r(845, sy), copyright_h=r(180, sy),
            status_y=r(700, sy), status_h=r(36, sy),
            hint_y=r(1030, sy), hint_h=r(34, sy),
        )
        d = SKINS / skin
        (d / "Media").mkdir(parents=True, exist_ok=True)
        (d / "BingImage.xml").write_text(body, encoding="utf-8")
        for asset in ("BingImage_panel.png", "BingImage_focus.png"):
            (d / "Media" / asset).write_bytes((SKINS / "Generic" / "Media" / asset).read_bytes())
        made += 1
        print("generated", skin, "%dx%d" % (w, h))
    print("total", made)


if __name__ == "__main__":
    main()
