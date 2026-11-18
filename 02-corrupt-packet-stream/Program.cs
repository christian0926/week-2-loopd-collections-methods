string[] packets = { "P-100", "CORRUPT", "P-101", "P-102", "CORRUPT", "P-103" };
int processedCount = 0;
int hvorMange = 0;
foreach (string packet in packets)
{
    // TODO: Bruk continue for CORRUPT.
    // TODO: Prosesser resten og øk processedCount.
    Console.WriteLine($"packet {packet} is beeing procesed");
    processedCount ++;
    if (packet == "CORRUPT")
    {
        continue;
    }
    else
    {
        hvorMange ++;
    }
}

Console.WriteLine($"Processed packets: {processedCount}");
Console.WriteLine($"{hvorMange} pakker er gjyldige");