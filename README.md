# Martem-Unity

## Start

Die Startszene zeigt das Martem-Logo und `PRESS TO START`. Ein Tippen oder
Klicken auf den Bildschirm, eine Tastaturtaste oder Start/A am Gamepad öffnet
das Hauptmenü. `Start` ist als erste Szene in den Build-Einstellungen
eingetragen; im Editor kann sie zum Testen direkt geöffnet werden.

## Kampf

Fighter1 ist der Spieler, Fighter2 kämpft automatisch. Tippen oder Klicken
startet im manuellen Modus eine zufällige Attacke. Mit der Schaltfläche
`TAP`/`AUTO` kann die Spielersteuerung umgeschaltet werden.

Weitere Eingaben während einer Attacke werden bis zu `maxBufferedAttacks`
gepuffert und nach der aktuellen Attacke ausgeführt. Außerhalb einer Attacke
verfallen Eingaben nach `attackBufferDuration` Sekunden. Eingaben auf
Bedienelementen lösen keinen Angriff aus. Trefferschaden wird durch die
Animationsevents ausgelöst und nur innerhalb der Reichweite angewendet.

Im Inspector lassen sich Buffer, Bewegung und Reichweiten einstellen. Unter
`attacks` werden Angriffe mit Animator-Index 0 oder 1, Schaden und Reichweite
konfiguriert. Die Geschwindigkeit und Erholungszeit der Attacken stehen im
Animator. Die Laufanimation fehlt derzeit im Projekt; bis eine neue Animation
zugewiesen wird, verwendet der Laufzustand die Idle-Animation.

Wenn die Lebenspunkte eines Kämpfers null erreichen, lädt der BattleManager
nach einer kurzen Verzögerung `GameOver` oder `Victory`. Beide Ergebnis-Szenen
bieten einen Neustart und die Rückkehr zur Modusauswahl.

## Modusauswahl

Im Hauptmenü und in der Modusauswahl werden Einträge ohne Button-Hintergrund
angezeigt. Der ausgewählte Eintrag wird durch seine Textfarbe hervorgehoben.
Einmal antippen wählt einen Modus, erneut antippen startet die Kampfszene.
Die Auswahl speichert den gewählten Modus; eigene Regeln für Training,
Best-of-3 und die übrigen Modi sind in der Kampfszene noch nicht implementiert.

## Menü-UI

`MenuUI` enthält gemeinsame Hilfen für Anker, Zeilenhöhen, vertikale Layouts
und Trennlinien. Hauptmenü und Modusauswahl behalten ihre eigenen Aktionen und
Einstellungen; Victory und GameOver verwenden denselben `ResultScreen`.
Die früher manuell erstellten Hauptmenü-Buttons liegen deaktiviert unter
`LegacyButtons`. In den Ergebnis-Szenen ist der alte `MenuContainer` ebenfalls
deaktiviert; neue Ergebnis-Buttons erstellt `ResultScreen` zur Laufzeit.
Zum Anpassen der Menüs die jeweiligen Controller im Inspector bearbeiten.
Die Menüeinträge und Ergebnis-Buttons haben keinen sichtbaren Hintergrund;
die Auswahl beziehungsweise Hervorhebung ändert die Textfarbe.
