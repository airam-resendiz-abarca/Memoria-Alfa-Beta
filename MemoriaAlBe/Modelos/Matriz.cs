using System.Numerics;

namespace MemoriaAlBe.Modelos
{
    // All the code in this file is included in all platforms.
    public class Matriz<T> where T : INumber<T>
    {

        private T[,] matrix;

        private uint x, y;

        public Matriz()
        {
            x = 0; y = 0;
        }

        public T this[int i, int j]
        {
            get
            {
                return matrix[i, j];
            }
            set
            {
                matrix[i, j] = value;
            }
        }

        public int[] shape
        {
            get { return [(int)x, (int)y]; }
        }

        public Matriz(uint x, uint y)
        {
            this.x = x;
            this.y = y;

            matrix = new T[this.x, this.y];
        }

        public Matriz(string matriz)
        {

            string[] filas = matriz.Split(";");
            y = (uint)filas.Length;
            x = (uint)filas[0].Split(",").Length;
            matrix = new T[x, y];
        }

        public static Matriz<T> operator *(Matriz<T> A, Matriz<T> B)
        {
            if (A.y != B.x) return null;

            uint p = A.x;
            uint m = B.y;

            Matriz<T> C = new Matriz<T>(p, m);

            for (uint i = 0; i < p; i++)
            {
                for (uint j = 0; j < m; j++)
                {
                    for (uint r = 0; r < A.y; r++)
                    {

                        C.matrix[i, j] += A.matrix[i, r] * B.matrix[r, j];

                    }

                }
            }

            return C;
        }

        public static Matriz<T> operator *(Matriz<T> A, T B)
        {
            uint p = A.x;
            uint m = A.y;

            Matriz<T> C = new Matriz<T>(p, m);

            for (uint i = 0; i < p; i++)
            {
                for (uint j = 0; j < m; j++)
                {

                    C.matrix[i, j] = A.matrix[i, j] * B;

                }
            }

            return C;
        }

        public static Matriz<T> operator +(Matriz<T> A, Matriz<T> B)
        {
            if (!sameDimension(A, B)) return null;

            uint p = A.x;
            uint m = B.y;

            Matriz<T> C = new Matriz<T>(p, m);

            for (uint i = 0; i < p; i++)
            {
                for (uint j = 0; j < m; j++)
                {

                    C.matrix[i, j] = A.matrix[i, j] + B.matrix[i, j];

                }
            }

            return C;
        }



        public static bool sameDimension(Matriz<T> A, Matriz<T> B)
        {
            try
            {
                if (A.x != B.x) return false;
                if (A.y != B.y) return false;
            }
            catch
            {
                return false;
            }

            return true;

        }



        public override string ToString()
        {
            string tex = "";
            for (uint i = 0; i < y; i++)
            {
                for (uint j = 0; j < x; j++)
                {

                    tex += matrix[j, i].ToString() + "\t";

                }
                tex += "\n";
            }

            return tex;
        }

        public Matriz<T> Transpuesta()
        {
            Matriz<T> C = new Matriz<T>(y, x);
            for (int i = 0; i < x; i++)
            {
                for (int j = 0; j < y; j++)
                {
                    C.matrix[j, i] = matrix[i, j];
                }
            }

            return C;
        }



        public static bool operator ==(Matriz<T> A, Matriz<T> B)
        {
            if (!sameDimension(A, B)) return false;

            for (int i = 0; i < A.x; i++)
            {
                for (int j = 0; j < A.y; j++)
                {
                    if (A[i, j] != B[i, j]) return false;
                }
            }

            return true;
        }

        public static bool operator !=(Matriz<T> A, Matriz<T> B)
        {
            if (!sameDimension(A, B)) return true;

            for (int i = 0; i < A.x; i++)
            {
                for (int j = 0; j < A.y; j++)
                {
                    if (A[i, j] != B[i, j]) return true;
                }
            }

            return false;
        }

    }
}
