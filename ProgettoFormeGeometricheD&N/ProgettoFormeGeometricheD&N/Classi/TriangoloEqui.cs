using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProgettoFormeGeometricheD_N.Classi
{
    internal class TriangoloEqui : FormaGeometricaRegolareSP
    {
        public TriangoloEqui(double lato)
        {
            this.lunghezza = lato;
        }
        public override double calcolaPerimetro()
        {
            return this.lunghezza * 3;
        }
        public override double calcolaArea()
        {
            return (Math.Sqrt(3) / 4) * this.lunghezza * this.lunghezza;
        }
    }
}
