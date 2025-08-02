using MemoriaAlBe.Modelos;
using System.Diagnostics;
using System.Drawing.Drawing2D;

namespace MemoriaAlBe
{
    public partial class Form1 : Form
    {
        MemoriaAB memoria;
        public Form1()
        {
            InitializeComponent();
            patronx.ColumnCount = 1;
            patrony.ColumnCount = 1;

            patronx.RowCount = 1;
            patrony.RowCount = 1;

            input.ColumnCount = 1;
            outputMax.ColumnCount = 1;
            outputMin.ColumnCount = 1;


        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            TextBox text = (TextBox)sender;
            int num;
            try
            {
                num = int.Parse(text.Text);
            }
            catch
            {
                return;
            }
            if (text == tamX)
            {
                patronx.RowCount = num;
            }
            else if (text == tamY)
            {
                patrony.RowCount = num;
            }

        }

        private void onAddPatron(object sender, EventArgs e)
        {
            if (memoria is null) memoria = new MemoriaAB();

            tamX.Enabled = false;
            tamY.Enabled = false;

            Matriz<int> patx = dataGrid2Matriz(patronx).Transpuesta();
            Matriz<int> paty = dataGrid2Matriz(patrony).Transpuesta();

            memoria.addPatron(paty, patx);
            showmtrxs.Text = memoria.ToString().Replace("\t","  ");

            input.RowCount = patronx.RowCount;
            outputMax.RowCount = outputMin.RowCount = patrony.RowCount;

            
        }

        private Matriz<int> dataGrid2Matriz(DataGridView A)
        {
            Matriz<int> mat = new Matriz<int>(
                (uint)A.ColumnCount,
                (uint)A.RowCount
                );

            for (int i = 0; i < A.ColumnCount; i++)
            {

                for (int j = 0; j < A.RowCount; j++)
                {
                    int val;
                    try { 
                        if(A[i, j].Value is null)
                        {
                            val = 0; 
                        }
                        else
                        {
                            val = int.Parse(A[i, j].Value.ToString());
                        }
                     }
                    catch { val = 0; }
                    mat[i, j] = val;
                }
            }
            return mat;
        }

        private void input_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            Matriz<int> inp = dataGrid2Matriz(input).Transpuesta();
            Matriz<int> max =  memoria.recPatronMax(inp);
            Matriz<int> min = memoria.recPatronMin(inp);

            fillData(max, outputMax);
            fillData(min, outputMin);
        }

        private void fillData(Matriz<int> source, DataGridView dest)
        {
            dest.RowCount = source.shape[1];
            dest.ColumnCount = source.shape[0];

            for(int i = 0; i < source.shape[0]; i++)
            {
                for(int j = 0; j < source.shape[1]; j++)
                {
                    dest[i, j].Value = source[i, j];
                }
            }
        }

        private void onClear(object sender, EventArgs e)
        {
            tamX.Text = tamY.Text = "";
            tamX.Enabled = true;
            tamY.Enabled = true;

            patronx.ColumnCount = 1;
            patronx.RowCount = 1;
            patrony.ColumnCount = 1;
            patrony.RowCount = 1;

            input.ColumnCount = 1;
            input.RowCount = 0;
            outputMax.ColumnCount = 1;
            outputMax.RowCount = 0;
            outputMin.ColumnCount = 1;
            outputMin.RowCount = 0;

            showmtrxs.Text = "";

            memoria = null;

        }
    }
}
