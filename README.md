# FanControl.TTTHXXXV2UltraExLT
Themaltake THXXX V2 Ultra EX Liquid Temperature Sensor Plugin for FanControl

## Note
I only tested it with the Thermaltake TH420 V2 Ultra Ex - but should work in theory with all THXXX AOIs from Thermaltake as they should all have the same sensor, and hopefully it's also always on the same interface.
Also note that C# is not my usual stupidity work, so please don't blame me for how messy it is :)
And use at own Risk, of course!

### Install
Download latest relase from [Releases](https://github.com/Plopsi/FanControl.TTTHXXXV2UltraExLT/releases) and extract the content, including the subdirectory, into the Pugins folder of [FanControl](https://github.com/Rem0o/FanControl.Releases).
The plugin uses [HidSharp](https://github.com/IntergatedCircuits/HidSharp), which ships with FanControl, so no further DLL is needed. When updating from an older release, delete its `HidLibrary.dll`.

If it is working corretly you should find the Sensor in the list:

![grafik](https://github.com/user-attachments/assets/a2564837-37dc-4a46-8272-aa6556aeb542)

and under Settings the Liquid Temperature sensor should appear

![grafik](https://github.com/user-attachments/assets/27c768c2-8ed8-4ed9-884c-5a799c62e029)

Thats it, have fun :)
