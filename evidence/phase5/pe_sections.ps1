$path = 'C:\Program Files (x86)\Steam\steamapps\common\Rob Run\ROB RUN_Data\Plugins\x86_64\GameAssembly.dll'
$fs = [IO.File]::OpenRead($path)
$br = New-Object IO.BinaryReader($fs)
$fs.Seek(0x3C, 'Begin') | Out-Null
$pe = $br.ReadInt32()
$fs.Seek($pe, 'Begin') | Out-Null
$sig = $br.ReadUInt32()
$machine = $br.ReadUInt16(); $numSec = $br.ReadUInt16()
$ts = $br.ReadUInt32(); $ptrSym = $br.ReadUInt32(); $numSym = $br.ReadUInt32()
$optSize = $br.ReadUInt16(); $chars = $br.ReadUInt16()
$optStart = $fs.Position
$magic = $br.ReadUInt16()
$fs.Seek($optStart + 0x10, 'Begin') | Out-Null
$entry = $br.ReadUInt32()
$fs.Seek($optStart + 0x18, 'Begin') | Out-Null
$imageBase = $br.ReadUInt64()
$fs.Seek($optStart + 0x38, 'Begin') | Out-Null
$sizeOfImage = $br.ReadUInt32()
$fs.Seek($optStart + 0x6C, 'Begin') | Out-Null
$numDirs = $br.ReadUInt32()
$exportRva = $br.ReadUInt32(); $exportSize = $br.ReadUInt32()
"pe=0x{0:X} machine=0x{1:X} sections={2} timestamp=0x{3:X} imageBase=0x{4:X} sizeOfImage=0x{5:X}" -f $pe,$machine,$numSec,$ts,$imageBase,$sizeOfImage
"exportRva=0x{0:X} exportSize=0x{1:X}" -f $exportRva,$exportSize
$secOff = $optStart + $optSize
$fs.Seek($secOff, 'Begin') | Out-Null
for ($i=0; $i -lt $numSec; $i++) {
  $name = [Text.Encoding]::ASCII.GetString($br.ReadBytes(8)).TrimEnd([char]0)
  $vsize = $br.ReadUInt32(); $vaddr = $br.ReadUInt32(); $rawSize = $br.ReadUInt32(); $rawPtr = $br.ReadUInt32()
  $br.ReadUInt32() | Out-Null; $br.ReadUInt32() | Out-Null
  $br.ReadUInt16() | Out-Null; $br.ReadUInt16() | Out-Null
  $br.ReadUInt32() | Out-Null
  "{0,-8} va=0x{1:X8} vsize=0x{2:X8} raw=0x{3:X8} chars=0x{4:X8}" -f $name,$vaddr,$vsize,$rawPtr,$rawSize
}
$br.Close(); $fs.Close()
