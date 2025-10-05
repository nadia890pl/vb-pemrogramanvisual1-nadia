Imports System

Module Program
    Sub Main(args As String())
        Console.Write("Masukkan Nama: ")
        Dim nama As String = Console.ReadLine()

        Console.Write("Masukkan Program Studi: ")
        Dim prodi As String = Console.ReadLine()

        Console.Write("Masukkan Nama Kampus: ")
        Dim kampus As String = Console.ReadLine()

        Console.Write("Masukkan Hobi: ")
        Dim hobi As String = Console.ReadLine()

        Console.WriteLine()
        Console.WriteLine("Halo, nama saya adalah " & nama)
        Console.WriteLine("Saya Kuliah di Jurusan " & prodi & " di " & kampus)
        Console.WriteLine("Saya Memiliki Hobi " & hobi)
        Console.WriteLine()

        '--------Operasi Matematika--------
        Console.Write("Masukkan bilangan pertama: ")
        Dim a As Double = Convert.ToDouble(Console.ReadLine())
        Console.Write("Masukkan bilangan kedua: ")
        Dim b As Double = Convert.ToDouble(Console.ReadLine())

        Dim tambah As Double = Math.Abs(a + b)
        Dim kali As Double = Math.Abs(a * b)
        Dim bagi As Double = 0
        Dim modulus As Double = 0

        If b <> 0 Then
            bagi = Math.Abs(a / b)
            modulus = Math.Abs(a Mod b)
        Else
            Console.WriteLine("Pembagian dan modulus tidak dapat dilakukan karena bilangan kedua = 0")
        End If

        Console.WriteLine("Hasil Penjumlahan: " & tambah)
        Console.WriteLine("Hasil Perkalian: " & kali)
        If b <> 0 Then
            Console.WriteLine("Hasil Pembagian: " & bagi)
            Console.WriteLine("Hasil Modulus: " & modulus)
        End If

        Console.WriteLine()
        Console.WriteLine("Tekan tombol apa saja untuk keluar...")
        Console.ReadKey()
    End Sub
End Module
