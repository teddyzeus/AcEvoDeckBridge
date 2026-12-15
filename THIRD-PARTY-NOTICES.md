# Third-party notices

`AcEvoBridge.exe` includes the .NET 8 runtime and Windows Forms, so that nothing has to be installed. Source: <https://github.com/dotnet/runtime>, <https://github.com/dotnet/winforms> and <https://github.com/dotnet/wpf>. The runtime itself includes other components, listed in [its own notices](https://github.com/dotnet/runtime/blob/main/THIRD-PARTY-NOTICES.TXT).

```
The MIT License (MIT)

Copyright (c) .NET Foundation and Contributors

All rights reserved.

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.
```

The layout of the game's shared memory (`bridge/src/AcEvoBridge/Telemetry/SharedFileOut.cs`) follows the [documentation published by KUNOS Simulazioni](https://www.assettocorsa.net/forum/index.php?threads/ace-shared-memory-api-documentation.83659/). Assetto Corsa EVO and its documentation belong to their owners; the MIT license of this repository covers this project's own code.
