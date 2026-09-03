# jctool-multi

`jctool-multi` is a multi-controller edition of
[CTCaer's Joy-Con Toolkit](https://github.com/CTCaer/jc_toolkit).

This project was produced by modifying the original Joy-Con Toolkit with the
assistance of AI coding agents. It is an independent community modification and
is not an official release by CTCaer or Nintendo.

## Changes from the original project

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

## Upstream references

- Original project: https://github.com/CTCaer/jc_toolkit
- Original discussion and releases: https://gbatemp.net/threads/tool-joy-con-toolkit-v1-0.478560/
- Protocol research: https://github.com/dekuNukem/Nintendo_Switch_Reverse_Engineering
- Linux HID reference: https://github.com/shinyquagsire23/HID-Joy-Con-Whispering
- Windows HID reference: https://github.com/shuffle2/nxpad

## License

This project retains the original Joy-Con Toolkit license: the
[MIT License](LICENSE), with the original copyright notice preserved.
