using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MemoriaAlBe.Modelos
{
    internal class MemoriaAB
    {
        public Matriz<int> matrxMax;
        public Matriz<int> matrxMin;

        private int alfa(int X, int Y)
        {
            if (X == 0 && Y == 0) return 1;
            else if (X == 0 && Y == 1) return 0;
            else if (X == 1 && Y == 0) return 2;
            else if (X == 1 && Y == 1) return 1;
            else return -1;
        }

        private int beta(int X, int Y)
        {
            if (X == 0 && Y == 0) return 0;
            else if (X == 0 && Y == 1) return 0;
            else if (X == 1 && Y == 0) return 0;
            else if (X == 1 && Y == 1) return 1;
            else if (X == 2 && Y == 0) return 1;
            else if (X == 2 && Y == 1) return 1;
            else return -1;
        }
        private void max(Matriz<int> A)
        {
            if (!Matriz<int>.sameDimension(A, matrxMax)) return;

            int[] shape = A.shape;
            for (int i = 0; i < shape[0]; i++)
            {
                for (int j = 0; j < shape[1]; j++)
                {
                    matrxMax[i, j] = A[i, j] > matrxMax[i, j] ? A[i, j] : matrxMax[i, j];
                }
            }
        }

        private void min(Matriz<int> A)
        {
            if (!Matriz<int>.sameDimension(A, matrxMin)) return;

            int[] shape = A.shape;
            for (int i = 0; i < shape[0]; i++)
            {
                for (int j = 0; j < shape[1]; j++)
                {
                    matrxMin[i, j] = A[i, j] < matrxMin[i, j] ? A[i, j] : matrxMin[i, j];
                }
            }
        }

        public Matriz<int> addPatron(Matriz<int> Y, Matriz<int> X)
        {
            uint x = (uint)X.shape[0];
            uint y = (uint)Y.Transpuesta().shape[1];
            Matriz<int> Yt = Y.Transpuesta();
            Matriz<int> C = new Matriz<int>(x, y);
            Matriz<int> C1 = new Matriz<int>(x, y);


            for (int i = 0; i < y; i++)
            {
                for (int j = 0; j < x; j++)
                {
                    C[j, i] = alfa(Yt[0, i], X[j, 0]);
                    C1[j, i] = alfa(Yt[0, i], X[j, 0]);
                }
            }

            if (matrxMax is null) matrxMax = C;
            else
            {
                max(C);
            }

            if (matrxMin is null) matrxMin = C1;
            else
            {
                min(C1);
            }
            return C;
        }

        public Matriz<int> recPatronMax(Matriz<int> X)
        {
            if (matrxMax.shape[0] != X.shape[0]) return null;
            Matriz<int> Yrec = new Matriz<int>(1, (uint)matrxMax.shape[1]);

            int y = matrxMax.shape[1];
            int x = X.shape[0];

            for (int j = 0; j < y; j++)
            {
                int val = 1;
                for (int i = 0; i < x; i++)
                {
                    int betaij = beta(matrxMax[i, j], X[i, 0]);
                    val = betaij < val ? betaij : val;
                }
                Yrec[0, j] = val;
            }

            return Yrec;
        }
        public Matriz<int> recPatronMin(Matriz<int> X)
        {
            if (matrxMin.shape[0] != X.shape[0]) return null;
            Matriz<int> Yrec = new Matriz<int>(1, (uint)matrxMin.shape[1]);

            int y = matrxMin.shape[1];
            int x = X.shape[0];

            for (int j = 0; j < y; j++)
            {
                int val = 0;
                for (int i = 0; i < x; i++)
                {
                    int betaij = beta(matrxMin[i, j], X[i, 0]);
                    val = betaij > val ? betaij : val;
                }
                Yrec[0, j] = val;
            }

            return Yrec;
        }

        public override string ToString()
        {
            return matrxMax.ToString() + "\n\n" + matrxMin.ToString();
        }
    }
}
