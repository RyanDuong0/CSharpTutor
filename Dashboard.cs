using Microsoft.CodeAnalysis.CSharp.Scripting;
using Microsoft.CodeAnalysis.Scripting;
using System;
using System.IO;
using System.Media;
using System.Threading.Tasks;

namespace CSharpTutor
{
    public partial class Dashboard : Form
    {
        public Dashboard()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
        private void CodeEditor_TextChanged(object sender, EventArgs e)
        {

        }

        private async void btnRun_Click(object sender, EventArgs e)
        {
            txtOutput.Text = "Running...";
            var writer = new StringWriter();
            var oldOut = Console.Out;
            Console.SetOut(writer);

            try
            {
                var options = ScriptOptions.Default.AddReferences(
                    typeof(Console).Assembly,
                    typeof(System.Collections.Generic.List<>).Assembly,
                    typeof(System.Linq.Enumerable).Assembly
                    ) //add the DLL where Console lives
                    .AddImports("System"); //add namespaces
                await CSharpScript.RunAsync(CodeEditor.Text, options); //execute code
                txtOutput.Text = writer.ToString();
            }
            catch (Exception ex)
            {
                txtOutput.Text = ex.Message;
            }
            finally
            {
                Console.SetOut(oldOut);
            }
        }

        private void txtOutput_TextChanged_1(object sender, EventArgs e)
        {

        }
    }
}
