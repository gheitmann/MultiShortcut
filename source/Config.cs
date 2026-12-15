using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace MediaPortal.MultiShortcut
{
  public partial class Config : Form
  {
    public Config()
    {
      InitializeComponent();
    }

    public void SetPropertyGrid(object o)
    {
      propertyGrid1.SelectedObject = o;
    }
  }
}