using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace ProgettoFormeGeometricheD_N.Classi
{
    internal class Quadrato : FormaGeometricaRegolareSP
    {
        public Quadrato(double lato)
        {
            this.lunghezza = lato;
        }
        public override double calcolaPerimetro()
        {
            return this.lunghezza * 4;
        }
        public override double calcolaArea()
        {
            return this.lunghezza * this.lunghezza;
        }
    }
}
