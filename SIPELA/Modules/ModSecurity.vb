Option Strict On
Option Explicit On

Imports System.Security.Cryptography
Imports System.Text

''' <summary>
''' Modul utilitas keamanan (Week 13): hashing password SHA-256.
''' </summary>
Public Module ModSecurity

    ''' <summary>
    ''' Menghitung hash SHA-256 dari teks masukan.
    ''' Encode UTF-8, output hex huruf kecil (format x2) sepanjang 64 karakter.
    ''' </summary>
    Public Function HashSHA256(ByVal rawText As String) As String
        Using sha256 As SHA256 = SHA256.Create()
            Dim bytes As Byte() = Encoding.UTF8.GetBytes(rawText)
            Dim hashBytes As Byte() = sha256.ComputeHash(bytes)
            Dim sb As New StringBuilder(hashBytes.Length * 2)
            For Each b As Byte In hashBytes
                sb.Append(b.ToString("x2"))
            Next
            Return sb.ToString()
        End Using
    End Function

End Module