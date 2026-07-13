Imports System
Imports System.Security.Cryptography
Imports System.IO
Imports System.Text

Namespace AesEverywhere
    Public Class AES256
        Public Const BlockSize As Integer = 16
        Public Const KeyLen As Integer = 32
        Public Const IvLen As Integer = 16
        Private key As Byte()
        Private iv As Byte()

        Public Function Encrypt(ByVal text As String, ByVal passphrase As String) As String
            Return Encrypt(Encoding.UTF8.GetBytes(text), passphrase)
        End Function

        Public Function Encrypt(ByVal data As Byte(), ByVal passphrase As String) As String
            Using random = New RNGCryptoServiceProvider()
                Dim salt As Byte() = New Byte(7) {}
                random.GetBytes(salt)
                DeriveKeyAndIv(passphrase, salt)
                Dim encrypted As Byte()

                Using aes = New RijndaelManaged()
                    aes.BlockSize = BlockSize * 8
                    aes.Mode = CipherMode.CBC
                    aes.Padding = PaddingMode.PKCS7
                    aes.Key = key
                    aes.IV = iv
                    Dim encryptor As ICryptoTransform = aes.CreateEncryptor(aes.Key, aes.IV)

                    Using msEncrypt = New MemoryStream()

                        Using csEncrypt = New CryptoStream(msEncrypt, encryptor, CryptoStreamMode.Write)
                            csEncrypt.Write(data, 0, data.Length)
                            csEncrypt.FlushFinalBlock()
                            encrypted = msEncrypt.ToArray()
                        End Using
                    End Using
                End Using

                Return System.Convert.ToBase64String(Concat(Concat("Salted__", salt), encrypted))
            End Using
        End Function

        Public Function Decrypt(ByVal encrypted As String, ByVal passphrase As String) As String
            Return Encoding.UTF8.GetString(DecryptToBytes(encrypted, passphrase))
        End Function

        Public Function DecryptToBytes(ByVal encrypted As String, ByVal passphrase As String) As Byte()
            Dim ct As Byte() = System.Convert.FromBase64String(encrypted)

            If ct Is Nothing OrElse ct.Length <= 0 Then
                Return New Byte(-1) {}
            End If

            Dim salted As Byte() = New Byte(7) {}
            Array.Copy(ct, 0, salted, 0, 8)

            If Encoding.UTF8.GetString(salted) <> "Salted__" Then
                Return New Byte(-1) {}
            End If

            Dim salt As Byte() = New Byte(7) {}
            Array.Copy(ct, 8, salt, 0, 8)
            Dim cipherText As Byte() = New Byte(ct.Length - 16 - 1) {}
            Array.Copy(ct, 16, cipherText, 0, ct.Length - 16)
            DeriveKeyAndIv(passphrase, salt)
            Dim decrypted As Byte()

            Using aes = New RijndaelManaged()
                aes.BlockSize = BlockSize * 8
                aes.Mode = CipherMode.CBC
                aes.Padding = PaddingMode.PKCS7
                aes.Key = key
                aes.IV = iv
                Dim decryptor As ICryptoTransform = aes.CreateDecryptor(aes.Key, aes.IV)

                Using msDecrypt = New MemoryStream()

                    Using csDecrypt = New CryptoStream(msDecrypt, decryptor, CryptoStreamMode.Write)
                        csDecrypt.Write(cipherText, 0, cipherText.Length)
                        csDecrypt.FlushFinalBlock()
                        decrypted = msDecrypt.ToArray()
                    End Using
                End Using
            End Using

            Return decrypted
        End Function

        Protected Sub DeriveKeyAndIv(ByVal passphrase As String, ByVal salt As Byte())
            Dim md5 As MD5 = md5.Create()
            key = New Byte(31) {}
            iv = New Byte(15) {}
            Dim dx As Byte() = New Byte() {}
            Dim salted As Byte() = New Byte() {}
            Dim pass As Byte() = Encoding.UTF8.GetBytes(passphrase)

            For i As Integer = 0 To (KeyLen + IvLen / 16) - 1
                dx = Concat(Concat(dx, pass), salt)
                dx = md5.ComputeHash(dx)
                salted = Concat(salted, dx)
            Next

            Array.Copy(salted, 0, key, 0, KeyLen)
            Array.Copy(salted, KeyLen, iv, 0, IvLen)
        End Sub

        Private Shared Function Concat(ByVal a As Byte(), ByVal b As Byte()) As Byte()
            Dim output As Byte() = New Byte(a.Length + b.Length - 1) {}

            For i As Integer = 0 To a.Length - 1
                output(i) = a(i)
            Next

            For j As Integer = 0 To b.Length - 1
                output(a.Length + j) = b(j)
            Next

            Return output
        End Function

        Private Shared Function Concat(ByVal a As String, ByVal b As Byte()) As Byte()
            Return Concat(Encoding.UTF8.GetBytes(a), b)
        End Function
    End Class
End Namespace
