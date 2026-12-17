using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProgettoFormeGeometricheD_N.Classi
{
    internal abstract class FormaGeometricaRegolareSP
    {
        protected double lunghezza;

        //costruttore default

        public abstract double calcolaPerimetro();
        public abstract double calcolaArea();

    }
}
