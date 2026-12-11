using System;
using System.Collections;

namespace Proje2
{
    public class Kuyruk : IEnumerable
    {
        private object[] _elemanlar = new object[4];
        private int _bas = 0;
        private int _son = 0;
        private int _elemanSayisi = 0;

        public int ElemanSayisi => _elemanSayisi;

        public void KuyrugaGir(object deger)
        {
            if (_elemanSayisi == _elemanlar.Length)
            {
                object[] yeni = new object[_elemanlar.Length * 2];
                for (int i = 0; i < _elemanSayisi; i++)
                    yeni[i] = _elemanlar[(_bas + i) % _elemanlar.Length];
                _elemanlar = yeni;
                _bas = 0;
                _son = _elemanSayisi;
            }
            _elemanlar[_son] = deger;
            _son = (_son + 1) % _elemanlar.Length;
            _elemanSayisi++;
        }

        public object KuyruktanCik()
        {
            if (_elemanSayisi == 0) throw new InvalidOperationException("Kuyruk boş.");
            object cikan = _elemanlar[_bas];
            _elemanlar[_bas] = null;
            _bas = (_bas + 1) % _elemanlar.Length;
            _elemanSayisi--;
            return cikan;
        }

        public object Bak()
        {
            if (_elemanSayisi == 0) throw new InvalidOperationException("Kuyruk boş.");
            return _elemanlar[_bas];
        }

        public void Temizle()
        {
            Array.Clear(_elemanlar, 0, _elemanlar.Length);
            _bas = 0;
            _son = 0;
            _elemanSayisi = 0;
        }

        public object[] Diziye()
        {
            object[] dizi = new object[_elemanSayisi];
            for (int i = 0; i < _elemanSayisi; i++)
                dizi[i] = _elemanlar[(_bas + i) % _elemanlar.Length];
            return dizi;
        }

        public IEnumerator GetEnumerator()
        {
            for (int i = 0; i < _elemanSayisi; i++)
                yield return _elemanlar[(_bas + i) % _elemanlar.Length];
        }
    }
}