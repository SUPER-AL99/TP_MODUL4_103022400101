KodePos infoKodePos = new KodePos();

// Memanggil method untuk mengecek beberapa kelurahan
Console.WriteLine("Kode Pos Batununggal: " + infoKodePos.getKodePos("Batununggal"));
Console.WriteLine("Kode Pos Wates: " + infoKodePos.getKodePos("Wates"));

Console.WriteLine("\n--- Simulasi Door Machine ---");
DoorMachine pintu = new DoorMachine(); // Otomatis ngeprint "Pintu terkunci" dari awal
pintu.BukaPintu(); // Transisi ke Terbuka
pintu.KunciPintu(); // Transisi ke Terkunci lagi