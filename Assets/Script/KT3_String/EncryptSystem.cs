using UnityEngine;
using TMPro;
using System;
using System.Text;
using System.Numerics;

public class EncryptSystem : MonoBehaviour
{
[SerializeField] private TMP_InputField Encrypt,Decrypt;
[SerializeField] private TMP_Dropdown StatusDecript,TypeEncrypt;
private Byte[] b;
private BigInteger Temp;
private String _Text;
public void UseButton()
{
if(StatusDecript.value == 0)
{
MakeEncrypt();
}
else
MakeDeEncrypt();
}
private void MakeEncrypt()
{
switch(TypeEncrypt.value)
{
    case 0:
        Encrypt.text = Decrypt.text.Replace("l","h");
        break;
    case 1:
        Encrypt.text = Decrypt.text.Replace("l","l//");
        break;
    case 2:
        Encrypt.text = Decrypt.text + "######";
        break;
    case 3:
    b = Encoding.Unicode.GetBytes(Decrypt.text);
    Temp = new BigInteger(b);
    Temp *= 2;
    _Text = Convert.ToString(Temp);
    Encrypt.text = _Text.Replace("3","3!").Replace("0","0O").Replace("1","!").Replace("2","2#");
        break;
}
}
private void MakeDeEncrypt()
{
    switch(TypeEncrypt.value)
{
    case 0:
        Decrypt.text = Encrypt.text.Replace("h","l");
        break;
    case 1:
        Decrypt.text = Encrypt.text.Replace("//","");
        break;
    case 2:
        Decrypt.text = Encrypt.text.TrimEnd('#');
        break;
    case 3:
    _Text.Replace("3!","3").Replace("!","1").Replace("2#","2").Replace("0O","0");
    Temp = BigInteger.Parse(_Text) / 2;
    b = Temp.ToByteArray();
    Decrypt.text = Convert.ToString(Encoding.UTF8.GetString(b));
        break;
}
}
}

