namespace kt_forms2;

public partial class Form1 : Form
{
    private string _filePath = "info.txt";
    private GroupBox _groupBox;
    private Label _label;
    private Button _button;

    private void Forma()
    {
        GroupBox _groupBox = new GroupBox()
        {
            Location = new Point(5, 5),
            Size = new Size(300, 200),
            Text = "Информация о авиабилетах"
        };
        this.Controls.Add(_groupBox);

        Label _label = new Label()
        {
            Location = new Point(10, 20),
            AutoSize = true
        };
        _groupBox.Controls.Add(_label);

        Button _button = new Button()
        {
            Text = "Вывести данные",
            Location = new Point(100, 215),
            AutoSize = true
        };
        this.Controls.Add(_button);

        _button.Click += (s, e) =>
        {
            _label.Text = File.ReadAllText(_filePath);
        };
    }

    public Form1()
    {
        InitializeComponent();
        Forma();
    }
}