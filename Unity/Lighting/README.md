**Artikel / Article** · URP + HDRP

**Video** · Video/URP + Video/HDRP (stärker leuchtende Wand / stronger wall emission). Die Messwerte im Beitrag beziehen sich auf die Originalszene. The article measurements refer to the original scene.

# ProjectMakers · Unity GI Lab

## Deutsch
Öffnen Sie URP und HDRP getrennt mit Unity 6000.6.3f1 auf einem Desktop mit Grafikunterstützung. Lassen Sie Unity die Pakete importieren. Öffnen Sie jeweils Assets/Room.unity. URP enthält die vorberechnete Beleuchtung.

Im Edit Mode erzeugt Light Lab → 3 Capture comparison vier Aufnahmen im Ordner Results des jeweiligen Projekts. Lassen Sie die Szene während des Laufs unverändert und warten Sie in der Console auf LAB finished. Bei einer Wiederholung werden die gleichnamigen Dateien überschrieben. 4 Capture movement erzeugt zwei Bildfolgen mit je 81 Bildern.

URP 0/1 zeigt die Kapsel an der Wand, 2/3 drei Meter weiter rechts. HDRP 0/1 zeigt die Wand, 2/3 den Schwenk um 33 Grad. Gerade Bildnummern sind die Kontrolle (APV-Gewicht 0 bzw. SSGI aus). Ungerade Nummern zeigen den Effekt. reference.txt enthält Pipeline, Bildnummer, x, y und mittlere RGB-Werte. Die Messfläche ist 32 × 32 Pixel groß. Mit Python 3 und Pillow können Sie python3 measure_rgb.py im entpackten Ordner ausführen.

HDRP im Play Mode · Wählen Sie Lighting und im Kontextmenü von Lighting Choice den Eintrag Preview local choice. Ändern Sie Offline Default zwischen balanced und quality und wiederholen Sie die Vorschau. Allow SSGI hat Vorrang, danach gilt die gespeicherte Spielerwahl, zuletzt die Vorgabe. Ein Live-Konto ist optional. Siehe unten.

## English
Open URP and HDRP separately in Unity 6000.6.3f1 on a graphics-capable desktop. Let package import finish and open Assets/Room.unity. The URP bake is included. In Edit Mode use Light Lab → 3 Capture comparison and wait for LAB finished. Files in Results are overwritten on repeat runs. 4 Capture movement writes 81 frames per mode. Even indices are the controls, odd indices enable the effect. The second pair moves the capsule 3 m or pans the camera 33 degrees. With Python 3 and Pillow installed, run python3 measure_rgb.py beside the two projects. Compare pipeline, frame, top-left x/y and mean RGB with reference.txt. Different devices may produce different pixels.

In HDRP Play Mode, select Lighting. Set Offline Default to balanced or quality and use Preview local choice from the Lighting Choice component menu after each change. Device permission takes priority over saved preference and default.

## Optional · horizOn
https://horizon.pm/quickstart/features/remote-config

After installing the Unity SDK in HDRP, add the HORIZON_SDK scripting define. Set the string lighting_profile to balanced or quality. After SDK initialization set allowSSGI, playerHasOverride and playerWantsSSGI from your game, then call await choice.LoadDefaultAsync() on the LightingChoice component. The sample does not automatically connect. No account data is included. Use your own project credentials locally.
