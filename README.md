# Joy-Con Toolkit (community fork)

A fork of [CTCaer's Joy-Con Toolkit](https://github.com/CTCaer/jc_toolkit) for
Windows. It combines bug fixes made here with features from other active forks.
It is not an official release by CTCaer or Nintendo, and parts of it were
written with the help of AI coding agents.

## Fixed in this fork

- Temperature on controllers with a newer motion sensor (it could show 176 C).
- Firmware check when loading an SPI backup, which read the wrong address.
- Left stick factory calibration: the Y maximum used the wrong byte (also
  fixed by Morph1984 in CTCaer/jc_toolkit#42).
- Failed battery, temperature and calibration reads are reported.

## Merged from other forks

- [luxzip/jctool-multi](https://github.com/luxzip/jctool-multi): up to four
  controllers, the simulator, and verified SPI backups and writes.
- [arpruss](https://github.com/arpruss/jc_toolkit): IR camera Pointing and
  Cluster modes, as ported by [HelaFaye](https://github.com/HelaFaye/jc_toolkit).
- [mas1850](https://github.com/mas1850/jc_toolkit): pastel color presets, also
  ported by HelaFaye.

## Multi-controller features

- Connect and manage up to four Joy-Con or Pro Controller devices.
- Keep per-device UI state and background tasks while switching slots.
- Show active tasks in a shared task overview.
- Allow HD Rumble playback and SPI backup tasks to continue per device.
- Provide an isolated four-device simulator for development and testing.
- Add SPI address restrictions, strict reply validation, verified backups,
  device identity checks, read-back verification, and a restricted expert
  command allowlist.

## Hardware safety

Normal SPI writes are restricted to known configuration and calibration areas;
bootloader, PatchRAM, OTA, and MCU firmware-update commands are not exposed by
the expert command interface. SPI backups are read twice per block and include
a SHA-256 sidecar file.

No software can remove the physical interruption risk of a multi-block restore.
Keep the controller powered and connected during writes, close other controller
tools, create a verified backup first, and do not terminate the program during
a Full Restore.

## Build requirements

- Visual Studio Build Tools with the MSVC v141 toolset and C++/CLI support.
- Microsoft .NET Framework 4.7.1 targeting pack.
- Build the `Release|x86` solution configuration.
- VS 2022 also works: pass `/p:PlatformToolset=v143` to MSBuild. The resulting
  executable then needs the Visual C++ 2015-2022 x86 Redistributable.

Runtime requirements for the resulting executable:

- Microsoft Visual C++ 2017 x86 Redistributable.
- Microsoft .NET Framework 4.7.1 on Windows versions where it is not included.

## Joy-Con connection simulator

`Release\JoyConSimulator.exe` provides four independently configurable virtual
controller slots without using physical controllers or a Bluetooth adapter.

1. Build `Release|x86`.
2. Run `Release\JoyConSimulator.exe`.
3. Configure each slot and select **Launch Toolkit**.
4. After changing simulated connections, select **Refresh** in Toolkit.

For a quick launch without the simulator window:

```text
jctool.exe --simulate L,R,L,R
```

`L`, `R`, and `P` represent Joy-Con (L), Joy-Con (R), and Pro Controller. The
simulated devices exist only inside the Toolkit process.

`jctool.exe --sim-self-test` checks reads, writes, backups and failure handling
against the simulator. Exit code 0 means every check passed.

## Upstream references

- Original project: https://github.com/CTCaer/jc_toolkit
- Original discussion and releases: https://gbatemp.net/threads/tool-joy-con-toolkit-v1-0.478560/
- Protocol research: https://github.com/dekuNukem/Nintendo_Switch_Reverse_Engineering
- Linux HID reference: https://github.com/shinyquagsire23/HID-Joy-Con-Whispering
- Windows HID reference: https://github.com/shuffle2/nxpad

## License

This project retains the original Joy-Con Toolkit license: the
[MIT License](LICENSE), with the original copyright notice preserved.
