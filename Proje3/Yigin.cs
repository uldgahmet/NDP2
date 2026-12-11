using System;
using System.Collections;

namespace Proje3
{
    public class Yigin : IEnumerable
    {
        private object[] _elemanlar = new object[4];
        private int _elemanSayisi = 0;

        public int ElemanSayisi => _elemanSayisi;

        public void Doldur(object deger)
        {
            if (_elemanSayisi == _elemanlar.Length)
            {
                object[] yeni = new object[_elemanlar.Length * 2];
                Array.Copy(_elemanlar, yeni, _elemanSayisi);
                _elemanlar = yeni;
            }
            _elemanlar[_elemanSayisi++] = deger;
        }

        public object Cek()
        {
            if (_elemanSayisi == 0)
                throw new InvalidOperationException("Yığın boş.");

            object ustteki = _elemanlar[--_elemanSayisi];
            _elemanlar[_elemanSayisi] = null;
            return ustteki;
        }

        public object Bak()
        {
            if (_elemanSayisi == 0)
                throw new InvalidOperationException("Yığın boş.");
            return _elemanlar[_elemanSayisi - 1];
        }

        public void Temizle()
        {
            Array.Clear(_elemanlar, 0, _elemanlar.Length);
            _elemanSayisi = 0;
        }

        public object[] Diziye()
        {
            object[] dizi = new object[_elemanSayisi];
            for (int i = 0; i < _elemanSayisi; i++)
                dizi[i] = _elemanlar[_elemanSayisi - 1 - i];
            return dizi;
        }

        public IEnumerator GetEnumerator()
        {
            for (int i = _elemanSayisi - 1; i >= 0; i--)
                yield return _elemanlar[i];
        }
    }
}