using System.Diagnostics;
using System.Numerics;
using System.Runtime.InteropServices;

namespace LinearAsociatorCA.Vistas;

public partial class F_Aprendizaje : ContentPage
{
    //_______________________Variables Privadas_________________

    private List<string> patrones;

    private Process my_Python;

    private string matrix;

    private string org_mtrx;

    private bool f_phase, s_phase, t_phase;

    //____________________Variables Publicas____________________
    public int Tam_y
    {
        get
        {
            try
            {
                return int.Parse(tam_y.Text);
            }
            catch
            {
                return 0;
            }
        }
        set
        {
            try
            {
                tam_y.Text = value.ToString();
            }
            catch
            {
                tam_y.Text = "0";
            }
        }
    }

    public bool[] Pat_y
    {
        get
        {
            bool[] patr = get_Text_Patron(pat_y.Text);

            if (patr == null) patr = get_Button_Patron(pat_y_VSL);

            return patr;
        }

        set
        {

            create_GUI(value, pat_y_VSL);
            create_Text(value);

        }
    }

    public string Matrix
    {
        get
        {
            return matrix;
        }
        set
        {
            matrix = value;
            OnPropertyChanged(nameof(Matrix));
        }
    }

    public bool can_Edit
    {
        get { return !f_phase; }
        set { f_phase = value; OnPropertyChanged(nameof(can_Edit)); }
    }

    public bool can_Show
    {
        get { return f_phase; }
        set { f_phase = value; OnPropertyChanged(nameof(can_Show)); }
    }



    //__________________Funciones____________________________

    private bool[] get_Text_Patron(string cadena)
    {
        bool[] patr = new bool[Tam_y];
        if (cadena == "" || cadena == null) return null;


        cadena = cadena.Replace(" ", "");
        string[] lista = cadena.Split(",");

        if (lista.Length != Tam_y) return null;


        for (int i = 0; i < Tam_y; i++)
        {
            patr[i] = (lista[i] == "1");
        }

        return patr;

    }

    private bool[] get_Button_Patron(StackLayout layout)
    {
        bool[] patr = new bool[Tam_y];
        if (layout.Children.Count != Tam_y) return null;

        int i = 0;
        foreach (Button boton in pat_y_VSL.Children)
        {
            patr[i] = (boton.Text == "1");
            i++;
        }

        return patr;
    }

    private void create_GUI(bool[] value, StackLayout layout)
    {
        layout.Children.Clear();

        foreach (bool state in value)
        {

            layout.Children.Add(create_Button(state));
        }
    }

    private void create_Text(bool[] value)
    {
        pat_y.TextChanged -= on_TextChanged;
        string texto = "";
        foreach (bool state in value)
        {
            texto += state ? "1," : "0,";
        }
        texto = texto.Remove(texto.Length - 1);
        pat_y.Text = texto;
        pat_y.TextChanged += on_TextChanged;

    }

    private Button create_Button(bool state)
    {
        Button nuevo = new Button {
            Text = state ? "1" : "0",
            FontSize = 14,
            FontAttributes = FontAttributes.Bold,
            BackgroundColor = state ? Colors.LightGreen : Colors.Gray,
            TextColor = state ? Colors.Gray : Colors.LightGreen,
            HeightRequest = 50

        };
        nuevo.Clicked += on_ButtonToogle;

        return nuevo;

    }

    private void on_TextChanged(object sender, TextChangedEventArgs e)
    {


        bool[] patron = Pat_y;
        if (patron == null) return;

        create_GUI(patron, pat_y_VSL);

    }

    private void on_ButtonToogle(object sender, EventArgs e)
    {
        Button bot = (Button)sender;
        bot.Text = (bot.Text == "1") ? "0" : "1";
        bool[] patron = get_Button_Patron(pat_y_VSL);
        Pat_y = patron;
    }

    private void on_AddPatron(object sernder, EventArgs e)
    {
        patrones.Add(pat_y.Text);
        Matrix += pat_y.Text + "\n";
    }

    private void on_Gen_Matrix(object sender, EventArgs e)
    {
        string vectors = "";
        foreach (string i in patrones)
        {
            vectors += i + "_";
        }

        vectors = vectors.Remove(vectors.Length - 1);
        string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Python");

        my_Python = new Process();
        my_Python.StartInfo.UseShellExecute = false;
        my_Python.StartInfo.CreateNoWindow = true;

        my_Python.StartInfo.RedirectStandardOutput = true;
        my_Python.StartInfo.RedirectStandardError = true;
        my_Python.StartInfo.RedirectStandardInput = true;

        my_Python.OutputDataReceived += get_Output;
        //my_Python.ErrorDataReceived += set_string_Error;

        my_Python.StartInfo.FileName = "python.exe";
        my_Python.StartInfo.Arguments = $"-u {path}\\main.py -M x {vectors}";

        my_Python.Start();
        my_Python.BeginOutputReadLine();
    }

    private void on_Rec_Patr(object sender, EventArgs e)
    {
        string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Python");

        my_Python = new Process();
        my_Python.StartInfo.UseShellExecute = false;
        my_Python.StartInfo.CreateNoWindow = true;

        my_Python.StartInfo.RedirectStandardOutput = true;
        my_Python.StartInfo.RedirectStandardError = true;
        my_Python.StartInfo.RedirectStandardInput = true;

        my_Python.OutputDataReceived += get_Patrones;
        //my_Python.ErrorDataReceived += set_string_Error;

        my_Python.StartInfo.FileName = "python.exe";
        my_Python.StartInfo.Arguments = $"-u {path}\\main.py -R m {org_mtrx}";

        my_Python.Start();
        my_Python.BeginOutputReadLine();
    }

    private void get_Output(object sender, DataReceivedEventArgs e)
    {
        if (e.Data != null)
        {
            Matrix = "";

            org_mtrx = e.Data;

            for (int i = 0; i < e.Data.Length; i++)
            {
                if (e.Data[i] == '_')
                {
                    Matrix += "\n";
                }
                else
                {
                    Matrix += e.Data[i];
                    Matrix += "   ";
                }


            }

        }
    }

    private void get_Patrones(object sender, DataReceivedEventArgs e)
    {
        if (e.Data != null)
        {
            Matrix = " --Patrones Recuperados--\n";
            int count = 1;
            for (int i = 0; i < e.Data.Length; i++)
            {
                if (e.Data[i] == '_')
                {
                    Matrix += $"\n ^--Patron {count}--^\n";
                    count++;
                }
                else
                {
                    Matrix += e.Data[i];
                    Matrix += "   ";
                }


            }

        }
    }

    private void on_LockClicked(object sender, EventArgs e)
    {
        f_phase = !f_phase;
        OnPropertyChanged(nameof(can_Show));
        OnPropertyChanged(nameof(can_Edit));
        patrones.Clear();
        Matrix = "";
        pat_y.Text = getZeros();
        pat_y.Placeholder = getZeros();
    }

    private string getZeros()
    {
        string texto = "";
        for(int i = 0; i < Tam_y; i++)
        {
            texto += "0,";
        }
        return texto.Remove(texto.Length - 1);
    }

    public F_Aprendizaje()
	{
		InitializeComponent();
        patrones = new List<string>();
        matrix = "";

        can_Edit = false;
	}
}