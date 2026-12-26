using System;
using System.IO;
using System.Linq;
using CodeWalker.GameFiles;

string dlcPath = Path.GetFullPath("dlc.rpf");
string clothesDir = Path.GetFullPath("clothes");

var outer = new RpfFile(dlcPath, "dlc.rpf");
outer.ScanStructure(null, err => Console.WriteLine(err));

var innerEntry = outer.AllEntries
    .OfType<RpfFileEntry>()
    .First(e => e.Name.Equals("mpclothes_male.rpf", StringComparison.OrdinalIgnoreCase));

byte[] innerBytes = outer.ExtractFile(innerEntry);
string tempInner = Path.GetFullPath("mpclothes_male.rpf");
File.WriteAllBytes(tempInner, innerBytes);

var inner = new RpfFile(tempInner, "mpclothes_male.rpf");
inner.ScanStructure(null, err => Console.WriteLine(err));

RpfDirectoryEntry targetDir = inner.AllEntries
    .OfType<RpfDirectoryEntry>()
    .FirstOrDefault(d => d.Name.Equals("mp_m_freemode_01_mp_m_clothes_01", StringComparison.OrdinalIgnoreCase))
    ?? RpfFile.CreateDirectory(inner.Root, "mp_m_freemode_01_mp_m_clothes_01");

foreach (string file in Directory.GetFiles(clothesDir))
{
    string name = Path.GetFileName(file);
    byte[] data = File.ReadAllBytes(file);
    RpfFile.CreateFile(targetDir, name, data, true);
    Console.WriteLine($"Packed: {name} ({data.Length} bytes)");
}

byte[] updatedInner = File.ReadAllBytes(tempInner);
RpfFile.CreateFile(innerEntry.Parent, innerEntry.Name, updatedInner, true);
Directory.CreateDirectory("out");
File.Copy(dlcPath, Path.Combine("out", "dlc.rpf"), true);
