Imports System

Module Module1
    Sub Main()
        ' Deklarasi variabel untuk menampung input
        Dim nama As String
        Dim prodi As String
        Dim kampus As String
        Dim hobi As String

        ' Input dari pengguna
        Console.Write("Masukkan nama Anda: ")
        nama = Console.ReadLine()

        Console.Write("Masukkan program studi: ")
        prodi = Console.ReadLine()

        Console.Write("Masukkan nama kampus: ")
        kampus = Console.ReadLine()

        Console.Write("Masukkan hobi Anda: ")
        hobi = Console.ReadLine()

        ' Menampilkan hasil output
        Console.WriteLine()
        Console.WriteLine("Halo, nama saya adalah " & nama)
        Console.WriteLine("Saya kuliah pada jurusan " & prodi & " di " & kampus)
        Console.WriteLine("Saya memiliki hobi " & hobi)


    End Sub
End Module
