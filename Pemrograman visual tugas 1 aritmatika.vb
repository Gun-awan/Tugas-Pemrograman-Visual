Module Module1
    Sub Main()
        Dim a, b As Double
        Dim hasilTambah, hasilKali, hasilBagi, hasilModulus As Double

        ' Input dari pengguna
        Console.Write("Masukkan bilangan pertama: ")
        a = Convert.ToDouble(Console.ReadLine())

        Console.Write("Masukkan bilangan kedua: ")
        b = Convert.ToDouble(Console.ReadLine())

        ' Operasi matematika
        hasilTambah = a + b
        hasilKali = a * b

        ' Hindari pembagian dengan nol
        If b <> 0 Then
            hasilBagi = a / b
            hasilModulus = a Mod b
        Else
            hasilBagi = 0
            hasilModulus = 0
            Console.WriteLine("Peringatan: Tidak dapat membagi dengan nol!")
        End If

        ' Pastikan semua hasil tidak minus
        hasilTambah = Math.Abs(hasilTambah)
        hasilKali = Math.Abs(hasilKali)
        hasilBagi = Math.Abs(hasilBagi)
        hasilModulus = Math.Abs(hasilModulus)

        ' Tampilkan hasil
        Console.WriteLine()
        Console.WriteLine("Hasil Penambahan : " & hasilTambah)
        Console.WriteLine("Hasil Perkalian  : " & hasilKali)
        Console.WriteLine("Hasil Pembagian  : " & hasilBagi)
        Console.WriteLine("Hasil Modulus    : " & hasilModulus)

        Console.ReadKey()
    End Sub
End Module

