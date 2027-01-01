# Third-party assets

PomoBar bundles the unmodified Mona Sans Regular and Mona Sans Mono Regular static TrueType fonts by GitHub. They are embedded as application resources, not installed in Windows. The accompanying SIL Open Font License 1.1, including the copyright notice, is in PomoBar.Wpf/Assets/Fonts/OFL.txt and is copied into build output.

Source: https://github.com/github/mona-sans
Pinned revision: 4bc6ba8b354c36b4fb66d32cd67b4c1f2beb0a06
Files: fonts/static/ttf/MonaSans-Regular.ttf and fonts/static/ttf/MonaSansMono-Regular.ttf

Pomotroid 1.7.1 uses the Mona Sans and Mona Sans Mono variable webfonts in its stylesheet. PomoBar uses static TrueType equivalents from the same upstream family for WPF. Its default dark palette values were read from Pomotroid v1.7.1's static/themes/pomotroid.json. This matches the default dark theme, not arbitrary user themes; automatic theme matching remains a later Objective 1 checkpoint. No Pomotroid application code or assets were modified.

References:
- https://github.com/Splode/pomotroid/blob/v1.7.1/src/app.css
- https://github.com/Splode/pomotroid/blob/v1.7.1/static/themes/pomotroid.json
