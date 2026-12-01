using StepBro.Core.Data;
using StepBro.Core.Logging;
using StepBro.HostSupport;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StepBro.UI.WinForms.Controls
{
    public class LogViewEntryComm : LogViewEntry
    {
        public LogViewEntryComm(LogEntry entry, long index) : base(entry, index)
        {
        }

        protected override int GetAndUpdateHeaderWidth(ChronoListViewPort.DynamicViewSettings settings, int input = 0)
        {
            var w = settings.LineCommHeaderWidth;
            if (input > w)
            {
                settings.LineCommHeaderWidth = input;
                return input;
            }
            return w;
        }

        protected override int GetIndentWidth(LogEntry entry)
        {
            return 4 + (m_entry.IndentLevel * 10);
        }

        protected override void PaintDetails(PaintEventArgs pe, ChronoListViewPort.IView view, ref Rectangle rect, EntryMarkState markings, Brush color)
        {
            var category = m_entry.Parent.Text;
            var text = this.GetDetailsText();
            if (text != null)
            {
                var colorText = this.TryGetSpecialBrush(color);
                var w = DrawTextField(pe.Graphics, view.NormalFont, colorText, text, ChronoListViewEntry.NormalStringFormat, ref rect);
                if (!String.IsNullOrEmpty(category) && category != IComponentLoggerSource.CAT_TEXT)
                {
                    var settings = view.ViewSettings;
                    int right = settings.LineCommDataWidth;
                    var r = rect.X + w + 50;
                    if (r > right)
                    {
                        settings.LineCommDataWidth = r;
                        right = r;
                    }
                    rect.X = right;

                    // TODO: Print decoding.
                    DrawTextField(pe.Graphics, view.NormalFont, Brushes.Plum, "<decoding>", ChronoListViewEntry.NormalStringFormat, ref rect);
                }
            }
        }

        protected override Brush TryGetSpecialBrush(Brush defaultBrush)
        {
            if (m_entry.Text.Contains("WARNING") || m_entry.Text.Contains("ERROR")) return Brushes.Red;
            return defaultBrush;
        }

    }
}
