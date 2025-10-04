Module Program

    Sub Main()
        Console.WriteLine("--- INPUT DATA DIRI ---")
        
        ' Input Nama
        Console.Write("Masukkan Nama Anda: ")
        Dim Nama As String = Console.ReadLine()
        
        ' Input Program Studi
        Console.Write("Masukkan Program Studi Anda: ")
        Dim ProgramStudi As String = Console.ReadLine()
        
        ' Input Nama Kampus
        Console.Write("Masukkan Nama Kampus Anda: ")
        Dim NamaKampus As String = Console.ReadLine()
        
        ' Input Hobi
        Console.Write("Masukkan Hobi Anda: ")
        Dim Hobi As String = Console.ReadLine()
        
        Console.WriteLine()
        
        ' Output Data Diri
        Console.WriteLine("--- OUTPUT DATA DIRI ---")
        Console.WriteLine($"Halo, nama saya adalah {Nama}")
        Console.WriteLine($"Saya kuliah pada jurusan {ProgramStudi} di {NamaKampus}")
        Console.WriteLine($"Saya memiliki hobi {Hobi}")
        
        Console.WriteLine()
        
        ' --------------------------------------------------
        
        ' BAGIAN 2: Operasi Aritmatika (Hasil Tidak Boleh Minus)
        Console.WriteLine("--- OPERASI ARITMATIKA (HASIL TIDAK BOLEH MINUS) ---")
        
        Dim Bilangan1 As Double
        Dim Bilangan2 As Double
        
        ' Input 2 Bilangan
        Console.Write("Masukkan Bilangan Pertama (Angka): ")
        ' Menggunakan Double.TryParse untuk memastikan input adalah angka
        While Not Double.TryParse(Console.ReadLine(), Bilangan1)
            Console.Write("Input tidak valid. Masukkan Bilangan Pertama (Angka): ")
        End While

        Console.Write("Masukkan Bilangan Kedua (Angka): ")
        While Not Double.TryParse(Console.ReadLine(), Bilangan2)
            Console.Write("Input tidak valid. Masukkan Bilangan Kedua (Angka): ")
        End While
        
        Console.WriteLine()
        
        ' Variabel untuk menyimpan hasil
        Dim HasilTambah As Double
        Dim HasilKurang As Double
        Dim HasilKali As Double
        Dim HasilBagi As Double
        Dim HasilModulus As Double

        ' Penambahan
        HasilTambah = Bilangan1 + Bilangan2
        Console.WriteLine($"Hasil Penambahan ({Bilangan1} + {Bilangan2}) = {Math.Abs(HasilTambah)}") ' Math.Abs() memastikan hasil tidak minus

        ' Pengurangan
        HasilKurang = Bilangan1 - Bilangan2
        Console.WriteLine($"Hasil Pengurangan ({Bilangan1} - {Bilangan2}) = {Math.Abs(HasilKurang)}") ' Math.Abs() memastikan hasil tidak minus
        
        ' Perkalian
        HasilKali = Bilangan1 * Bilangan2
        Console.WriteLine($"Hasil Perkalian ({Bilangan1} * {Bilangan2}) = {Math.Abs(HasilKali)}") ' Math.Abs() memastikan hasil tidak minus
        
        ' Pembagian
        If Bilangan2 <> 0 Then
            HasilBagi = Bilangan1 / Bilangan2
            Console.WriteLine($"Hasil Pembagian ({Bilangan1} / {Bilangan2}) = {Math.Round(Math.Abs(HasilBagi), 4)}") ' Dibatasi 4 desimal dan Math.Abs()
        Else
            Console.WriteLine("Pembagian tidak dapat dilakukan karena Bilangan Kedua adalah nol.")
        End If
        
        ' Modulus (Sisa Bagi)
        ' Modulus hanya bekerja dengan tipe Integer, jadi kita konversi dulu
        ' Dan hanya dilakukan jika pembagi (Bilangan2) bukan 0
        If Bilangan2 <> 0 AndAlso Math.Floor(Bilangan1) = Bilangan1 AndAlso Math.Floor(Bilangan2) = Bilangan2 Then
            ' Konversi ke Long untuk Modulus
            Dim Int1 As Long = CLng(Bilangan1)
            Dim Int2 As Long = CLng(Bilangan2)
            HasilModulus = Int1 Mod Int2
            Console.WriteLine($"Hasil Modulus ({Int1} Mod {Int2}) = {Math.Abs(HasilModulus)}") ' Math.Abs() memastikan hasil tidak minus
        ElseIf Bilangan2 = 0 Then
             Console.WriteLine("Modulus tidak dapat dilakukan karena Bilangan Kedua adalah nol.")
        Else
             Console.WriteLine("Modulus hanya didukung untuk bilangan bulat (integer).")
        End If

        ' Tahan jendela konsol agar tidak langsung tertutup
        Console.Write(vbCrLf + "Tekan sembarang tombol untuk keluar...")
        Console.ReadKey()

    End Sub

End Module
