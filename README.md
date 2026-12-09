# pup_unpacker
A utility to unpack PS5 update blobs that have been previously decrypted using [pup_decrypt](https://github.com/zecoxao/ps5-pup-decrypt/). this is based on [idc](https://github.com/idc)/[ps4-pup_unpack](https://github.com/idc/ps4-pup_unpack) rewritten with C++ and runs on Linux/macOS/Win32


## Note
This utility will not unpack the contents of nested filesystems. The filesystem images in updates are FAT32, exFAT, etc images and can be mounted or unpacked with other tools (for example 7zip with Formats exFAT).


## To Build
```
cmake .
make 
```


## Windows GUI
A simple graphical front-end for Windows is included in [`gui/PupUnpackerGui.cs`](gui/PupUnpackerGui.cs). It is a thin wrapper around `pup_unpacker.exe`: choose a decrypted `*.pup.dec` file and an output folder, then click **Unpack**. The tool's output is shown live in a log pane.

Build it with the C# compiler that ships with the .NET Framework (already present on Windows, no extra install needed):
```
csc /target:winexe /out:"PS5 PUP Unpacker.exe" /reference:System.Windows.Forms.dll /reference:System.Drawing.dll gui\PupUnpackerGui.cs
```
Keep the resulting `PS5 PUP Unpacker.exe` in the same folder as `pup_unpacker.exe` (the GUI looks for the unpacker next to itself).
