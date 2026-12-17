namespace unidad_1
{
    public partial class Form1 : Form
    {
        private readonly StaticMemoryEngine _staticMemory = new(5);
        private readonly DynamicMemoryEngine _dynamicMemory = new();

        public Form1()
        {
            InitializeComponent();
        }

        private void staticDemoButton_Click(object? sender, EventArgs e)
        {
            ShowLog(_staticMemory.RunFullDemo());
        }

        private void dynamicDemoButton_Click(object? sender, EventArgs e)
        {
            ShowLog(_dynamicMemory.RunFullDemo());
        }

        private void comparisonButton_Click(object? sender, EventArgs e)
        {
            ShowLog(ComparisonEngine.RunAll());
        }

        private void allTestsButton_Click(object? sender, EventArgs e)
        {
            var log = new List<string>();
            log.AddRange(_staticMemory.RunFullDemo());
            log.Add("\n");
            log.AddRange(_dynamicMemory.RunFullDemo());
            log.Add("\n");
            log.AddRange(ComparisonEngine.RunAll());
            ShowLog(log);
        }

        private void clearButton_Click(object? sender, EventArgs e)
        {
            outputTextBox.Clear();
            statusLabel.Text = "Salida limpiada. Selecciona una demostración.";
        }

        private void ShowLog(IEnumerable<string> log)
        {
            outputTextBox.Lines = log.ToArray();
            outputTextBox.SelectionStart = 0;
            outputTextBox.ScrollToCaret();
            statusLabel.Text = "Prueba ejecutada correctamente.";
        }
    }
}
