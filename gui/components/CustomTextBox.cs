namespace inventroy_system.gui.components
{
    public partial class CustomTextBox : UserControl
    {
        private Color borderColor = Color.Black;
        private int borderSize = 1;
        private bool underlinedStyle = false;
        // private string text;


        public CustomTextBox()
        {
            InitializeComponent();
        }

        public Color BorderColor
        {
            get => borderColor;
            set
            {
                borderColor = value;
                this.Invalidate();
            }
        }
        public int BorderSize
        {
            get => borderSize;
            set
            {
                borderSize = value;
                this.Invalidate();
            }
        }
        public bool UnderlinedStyle
        {
            get => underlinedStyle;
            set
            {
                underlinedStyle = value;
                this.Invalidate();
            }
        }

        public override Color BackColor
        {
            get => base.BackColor;

            set
            {
                base.BackColor = value;
                textBox.BackColor = value;
            }

        }

        public override Color ForeColor
        {
            get => base.ForeColor;

            set
            {
                base.ForeColor = value;
                textBox.ForeColor = value;
            }
        }

        public string Texts
        {
            get => textBox.Text;

            set => textBox.Text = value;
        }

        public bool TextEnabled
        {
            get => textBox.Enabled;

            set => textBox.Enabled = value;
        }

        public void ClearField()
        {
            textBox.Clear();
        }

        //public string Text1 { get => text; set => text = value; }

        //override paint to get bottom border
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Graphics graph = e.Graphics;
            //Draw border
            using (Pen penBorder = new Pen(borderColor, borderSize))
            {
                penBorder.Alignment = System.Drawing.Drawing2D.PenAlignment.Inset;

                if (underlinedStyle) //Line Style
                    graph.DrawLine(penBorder, 0, this.Height - 1, this.Width, this.Height - 1);
                else //Normal Style
                    graph.DrawRectangle(penBorder, 0, 0, this.Width - 0.5F, this.Height - 0.5F);
            }
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (this.DesignMode)
                updateControlHeight();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            updateControlHeight();
        }

        private void updateControlHeight()
        {
            if (textBox.Multiline == false)
            {
                int txtHeight = TextRenderer.MeasureText("Text", this.Font).Height + 1;
                textBox.Multiline = true;
                textBox.MinimumSize = new Size(0, txtHeight);
                textBox.Multiline = false;
                this.Height = textBox.Height + this.Padding.Top + this.Padding.Bottom;
            }
        }

        private void CustomTextBox_Load(object sender, EventArgs e)
        {

        }
    }
}
