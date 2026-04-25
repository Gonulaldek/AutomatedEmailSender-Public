using System.Drawing;
using System.Windows.Forms;

namespace OtoMatikMailGönder
{
    public partial class TransparentPanel : Panel
    {
        public TransparentPanel()
        {
            this.SetStyle(ControlStyles.SupportsTransparentBackColor, true);
            this.BackColor = Color.FromArgb(102, 0, 0, 0); // 102 alpha ≈ %40 opaklık (255 * 0.4)
        }
    }
}
