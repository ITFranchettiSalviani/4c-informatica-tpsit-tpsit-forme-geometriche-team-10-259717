using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProgettoFormeGeometricheD_N.Classi
{
    internal abstract class FormaGeometricaRegolareSP
    {
        private int lunghezza;

        //costruttore default

        public abstract int calcolaPerimetro();
        public abstract int calcolaArea();

    }
}
