using UnityEngine;
using TMPro;
using System;
using System.Text;
using System.Numerics;

public class EncryptSystem : MonoBehaviour
{
[SerializeField] private TMP_InputField _Encrypt,_Decrypt;
[SerializeField] private TMP_Dropdown _StatusDecript,_TypeEncrypt;
private Byte[] b;
private BigInteger Temp;
private String _Text;
public void UseButton()
{
if(_StatusDecript.value == 0)
{
MakeEncrypt();
}
else
MakeDecrypt();
}
private void MakeEncrypt()
{
switch(_TypeEncrypt.value)
{
    case 0:
        _Encrypt.text = _Decrypt.text.Replace("u","*");
        break;
    case 1:
        _Encrypt.text = _Decrypt.text.Replace("l","l//");
        break;
    case 2:
        _Encrypt.text = _Decrypt.text + "######";
        break;
    case 3:
    b = Encoding.Unicode.GetBytes(_Decrypt.text);
    Temp = new BigInteger(b);
    Temp *= 2;
    _Text = Convert.ToString(Temp);
    _Encrypt.text = _Text.Replace("3","3!").Replace("0","0O").Replace("1","!").Replace("2","2#");
        break;
    case 4:
    _Encrypt.text = _Decrypt.text.Replace("u","*").Replace("\n", ">") + "zzz";
        break;

}
}
private void MakeDecrypt()
{
    switch(_TypeEncrypt.value)
{
    case 0:
        _Decrypt.text = _Encrypt.text.Replace("*","u");
        break;
    case 1:
        _Decrypt.text = _Encrypt.text.Replace("//","");
        break;
    case 2:
        _Decrypt.text = _Encrypt.text.TrimEnd('#');
        break;
    case 3:
    _Text.Replace("3!","3").Replace("!","1").Replace("2#","2").Replace("0O","0");
    Temp = BigInteger.Parse(_Text) / 2;
    b = Temp.ToByteArray();
    _Decrypt.text = Convert.ToString(Encoding.UTF8.GetString(b));
        break;
    case 4:
    _Decrypt.text = _Encrypt.text.Replace("*","u").Replace("$","").Replace(">", "\n").TrimEnd('z');
    break;
}
}
}

