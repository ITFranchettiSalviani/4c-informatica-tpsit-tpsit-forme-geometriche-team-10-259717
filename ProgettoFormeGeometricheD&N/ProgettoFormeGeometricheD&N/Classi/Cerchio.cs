using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProgettoFormeGeometricheD_N.Classi
{
    internal class Cerchio : FormaGeometricaRegolareSP
    {
        public Cerchio(double lato)
        {
            this.lunghezza = lato;
        }

        public override double calcolaPerimetro()
        {
            return 2 * Math.PI * this.lunghezza;
        }
        public override double calcolaArea()
        {
            return Math.PI * this.lunghezza * this.lunghezza;
        }
    }
}
