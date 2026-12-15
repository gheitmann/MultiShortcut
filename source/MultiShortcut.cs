#region Copyright (C) 2005-today Team MediaPortal

/* 
 *	Copyright (C) 2005-today Team MediaPortal
 *	http://www.team-mediaportal.com
 *
 *  This Program is free software; you can redistribute it and/or modify
 *  it under the terms of the GNU General Public License as published by
 *  the Free Software Foundation; either version 2, or (at your option)
 *  any later version.
 *   
 *  This Program is distributed in the hope that it will be useful,
 *  but WITHOUT ANY WARRANTY; without even the implied warranty of
 *  MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE. See the
 *  GNU General Public License for more details.
 *   
 *  You should have received a copy of the GNU General Public License
 *  along with GNU Make; see the file COPYING.  If not, write to
 *  the Free Software Foundation, 675 Mass Ave, Cambridge, MA 02139, USA. 
 *  http://www.gnu.org/copyleft/gpl.html
 *
 */

#endregion

#region using
using System;
using System.Collections.Generic;
using System.Text;
using System.Diagnostics;
using System.Reflection;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;

using System.ComponentModel;

using MediaPortal.GUI.Library;
using MediaPortal.Dialogs;

using MediaPortal.Player;

#endregion

namespace MediaPortal.MultiShortcut
{
  public class MultiShortcut : GUIWindow, ISetupForm, IShowPlugin
  {
    #region Declarations

    // General
    protected internal int m_ID = -1;
    protected internal bool m_HandleMPWindow = false;
    protected internal bool m_RestartMP = false;
    protected internal bool m_StopPlayer = false;
    protected internal bool m_RestartPlayer = false;

    // Homescreen
    protected internal string m_Caption = String.Empty;
    protected internal string m_ButtonImg = String.Empty;
    protected internal string m_ButtonImgF = String.Empty;
    protected internal string m_Picture = String.Empty;
    protected internal bool m_MenuHidden = false;

    // Pre-Processing
    protected internal string m_PreDirectory = String.Empty;
    protected internal string m_PreExeFile = String.Empty;
    protected internal string m_PreArguments = String.Empty;
    protected internal bool m_PreUseVirtualKeyboard = false;
    protected internal bool m_PreUsePassword = false;
    protected internal string m_PreVirtualKeyboardTextInput = String.Empty;
    protected internal bool m_PreReplaceArguments = false;
    protected internal bool m_PreClearProperties = false;

    // Program
    protected internal string m_Directory;
    protected internal string m_ExeFile = String.Empty;
    protected internal string m_Arguments = String.Empty;
    protected internal bool m_UseVirtualKeyboard = false;
    protected internal bool m_UsePassword = false;
    protected internal string m_VirtualKeyboardTextInput = String.Empty;
    protected internal bool m_ReplaceArguments = false;
    protected internal bool m_ClearProperties = false;
    protected internal bool m_RunAfterPreviousExited = false;

    // Post-Processing
    protected internal string m_PostDirectory = String.Empty;
    protected internal string m_PostExeFile = String.Empty;
    protected internal string m_PostArguments = String.Empty;
    protected internal bool m_PostUseVirtualKeyboard = false;
    protected internal bool m_PostUsePassword = false;
    protected internal string m_PostVirtualKeyboardTextInput = String.Empty;
    protected internal bool m_PostReplaceArguments = false;
    protected internal bool m_PostClearProperties = false;
    protected internal bool m_PostRunAfterPreviousExited = false;

    // Common
    protected internal string m_Name = String.Empty;
    protected internal string m_ProgFile = String.Empty;

    int m_MP_WindowHWND = 0;
    XmlConfig XmlConfig = new XmlConfig();
    string _PluginLangFile = string.Empty;
    string _InstalledMPFolder = string.Empty;
    string _FilePlayed = string.Empty;
    double _CurrentPosition = 0;
    bool _PluginLangFileExist = false;
    bool _MPWindowHidden = false;
    bool _PlayerNeedRestart = false;

    #endregion

    #region ISetupForm Members
    public MultiShortcut()
    {
      m_Name = System.Reflection.Assembly.GetExecutingAssembly().Location;
      string[] nameParts = m_Name.Split('\\');
      m_Name = nameParts[nameParts.Length - 1];
      nameParts = m_Name.Split('.');
      if (nameParts.Length > 0)
      {
        m_Name = nameParts[0];
        m_ID = FindID(ref m_Name);
      }

      using (MediaPortal.Profile.Settings xmlreader = new MediaPortal.Profile.Settings(MediaPortal.Configuration.Config.GetFile(MediaPortal.Configuration.Config.Dir.Config, "MultiShortcut.xml")))
      {
        m_ID = xmlreader.GetValueAsInt(m_Name, "pluginid", -1);
        m_HandleMPWindow = xmlreader.GetValueAsInt(m_Name, "handlempwindow", 1) == 0;
        m_Caption = xmlreader.GetValueAsString(m_Name, "caption", string.Empty);
        m_ButtonImg = xmlreader.GetValueAsString(m_Name, "buttonimage", string.Empty);
        m_ButtonImgF = xmlreader.GetValueAsString(m_Name, "buttonimagefocus", string.Empty);
        m_Picture = xmlreader.GetValueAsString(m_Name, "picture", string.Empty);
        m_MenuHidden = xmlreader.GetValueAsBool(m_Name, "menuhidden", false);
        m_PreDirectory = xmlreader.GetValueAsString(m_Name, "PreDirectory", string.Empty);
        m_PreExeFile = xmlreader.GetValueAsString(m_Name, "PreExefile", string.Empty);
        m_PreArguments = xmlreader.GetValueAsString(m_Name, "PreArguments", string.Empty);
        m_PreUseVirtualKeyboard = xmlreader.GetValueAsBool(m_Name, "PreUseVirtualKeyboard", false);
        m_PreUsePassword = xmlreader.GetValueAsBool(m_Name, "PreUsePassword", false);
        m_PreReplaceArguments = xmlreader.GetValueAsBool(m_Name, "PreReplaceArguments", false);
        m_PreClearProperties = xmlreader.GetValueAsBool(m_Name, "PreClearProperties", false);
        m_Directory = xmlreader.GetValueAsString(m_Name, "directory", string.Empty);
        m_ExeFile = xmlreader.GetValueAsString(m_Name, "exefile", string.Empty);
        m_Arguments = xmlreader.GetValueAsString(m_Name, "arguments", string.Empty);
        m_UseVirtualKeyboard = xmlreader.GetValueAsBool(m_Name, "UseVirtualKeyboard", false);
        m_UsePassword = xmlreader.GetValueAsBool(m_Name, "UsePassword", false);
        m_ReplaceArguments = xmlreader.GetValueAsBool(m_Name, "ReplaceArguments", false);
        m_ClearProperties = xmlreader.GetValueAsBool(m_Name, "ClearProperties", false);
        m_RunAfterPreviousExited = xmlreader.GetValueAsBool(m_Name, "RunAfterPreviousExited", false);
        m_PostDirectory = xmlreader.GetValueAsString(m_Name, "PostDirectory", string.Empty);
        m_PostExeFile = xmlreader.GetValueAsString(m_Name, "PostExefile", string.Empty);
        m_PostArguments = xmlreader.GetValueAsString(m_Name, "PostArguments", string.Empty);
        m_PostUseVirtualKeyboard = xmlreader.GetValueAsBool(m_Name, "PostUseVirtualKeyboard", false);
        m_PostUsePassword = xmlreader.GetValueAsBool(m_Name, "PostUsePassword", false);
        m_PostReplaceArguments = xmlreader.GetValueAsBool(m_Name, "PostReplaceArguments", false);
        m_PostClearProperties = xmlreader.GetValueAsBool(m_Name, "PostClearProperties", false);
        m_PostRunAfterPreviousExited = xmlreader.GetValueAsBool(m_Name, "PostRunAfterPreviousExited", false);
        m_RestartMP = xmlreader.GetValueAsBool(m_Name, "RestartMP", false);
        m_StopPlayer = xmlreader.GetValueAsBool(m_Name, "StopPlayer", false);
        m_RestartPlayer = xmlreader.GetValueAsBool(m_Name, "RestartPlayer", false);

        if (m_ExeFile.Length > 0)
        {
          string[] parts = m_ExeFile.Split('\\');
          if (parts.Length > 0) m_ProgFile = parts[parts.Length - 1];
        }
      }

      if (m_ID < 0)
      {
        List<int> lst = new List<int>(25);

        foreach (object o in PluginManager.GUIPlugins)
        {
          ISetupForm form = o as ISetupForm;
          if (form != null) lst.Add(form.GetWindowId());
        }

        foreach (object o in PluginManager.NonGUIPlugins)
        {
          ISetupForm form = o as ISetupForm;
          if (form != null) lst.Add(form.GetWindowId());
        }

        foreach (object o in PluginManager.WakeablePlugins)
        {
          ISetupForm form = o as ISetupForm;
          if (form != null) lst.Add(form.GetWindowId());
        }

        Random rd = new Random((int)DateTime.Now.Ticks);
        int id = rd.Next(1000, 9000);
        while (IsInList(lst, id)) id = rd.Next(1000, 9000);

        m_ID = id;

        // need to store pluginid here to avoid a new random and grant static ID (saved only when hit OK on MP main Config) 
        using (MediaPortal.Profile.Settings xmlwrite = new MediaPortal.Profile.Settings(MediaPortal.Configuration.Config.GetFile(MediaPortal.Configuration.Config.Dir.Config, "MultiShortcut.xml")))
        {
          xmlwrite.SetValue(m_Name, "pluginid", m_ID);
        }
      }

      // Find the MP Core Version
      string pathInstallMP = MediaPortal.Configuration.Config.GetFolder(MediaPortal.Configuration.Config.Dir.Base);
      FileVersionInfo MPCore = FileVersionInfo.GetVersionInfo(pathInstallMP + "\\Core.dll");

      // Choose correct XML language Section depending on MP Version
      string XMLMPLanguageSection = String.Empty;
      bool isMPOlderThan1dot2 = true;
      isMPOlderThan1dot2 = !(MPCore.FileMajorPart > 1 || MPCore.FileMinorPart > 1 || MPCore.FileBuildPart > 6);
      if (isMPOlderThan1dot2)
      {
        XMLMPLanguageSection = "general";
      }
      else
      {
        XMLMPLanguageSection = "gui";
      }

      _PluginLangFile = MediaPortal.Configuration.Config.GetSubFolder(MediaPortal.Configuration.Config.Dir.Language, "MultiShortcut\\strings_en.xml");
      _PluginLangFileExist = File.Exists(_PluginLangFile);

      if (_PluginLangFileExist)
      {
        MediaPortal.Profile.Settings s = new MediaPortal.Profile.Settings(MediaPortal.Configuration.Config.GetFile(MediaPortal.Configuration.Config.Dir.Config, "MediaPortal.xml"));
        string strLanguage = s.GetValueAsString(XMLMPLanguageSection, "language", "English");
        LocalizeStrings.Load(strLanguage);
      }

      _InstalledMPFolder = AppDomain.CurrentDomain.BaseDirectory;
    }

    private bool IsInList(List<int> lst, int id)
    {
      foreach (int i in lst)
        if (i == id) return true;

      return false;
    }

    private int FindID(ref string name)
    {
      int i = name.LastIndexOf('_');
      if (i < 0)
        return -1;
      else
      {
        try
        {
          int newID = Convert.ToInt32(name.Substring(i + 1));
          name = name.Substring(0, i);
          return newID;
        }
        catch (Exception e)
        {
          Log.Error(e);
          return -1;
        }
      }
    }

    public string Author()
    {
      return "kuerb, Framug";
    }

    public bool CanEnable()
    {
      return true;
    }

    public bool DefaultEnabled()
    {
      return true;
    }

    public string Description()
    {
      string description = "Adds button to homepage (dynamic id or static id !)";
      if (_PluginLangFileExist)
      {
        description = LocalizeStrings.Get((int)LocalizedMessages.Description);
      }

      return description;
    }

    public bool GetHome(out string strButtonText, out string strButtonImage, out string strButtonImageFocus, out string strPictureImage)
    {
      strButtonText = m_Caption.Length > 0 ? m_Caption : "-no name-";
      if (_PluginLangFileExist)
      {
        strButtonText = m_Caption.Length > 0 ? m_Caption : LocalizeStrings.Get((int)LocalizedMessages.noname);
      }

      strButtonImage = m_ButtonImg;
      strButtonImageFocus = m_ButtonImgF;
      strPictureImage = m_Picture;

      if (m_MenuHidden)
      {
        return false;
      }
      else
      {
        return true;
      }
    }

    public int GetWindowId()
    {
      return m_ID;
    }

    public bool HasSetup()
    {
      return true;
    }

    public string PluginName()
    {
      return String.Format(m_Name);
    }

    public void ShowPlugin()
    {
      if (!_PluginLangFileExist)
      {
        MessageBox.Show("Missing file ! : " + _PluginLangFile);
        return;
      }
      Config cf = new Config();
      cf.SetPropertyGrid(new ConfigWrapper(this));

      // Initialize labels with translated xml values
      cf.Text = LocalizeStrings.Get((int)LocalizedMessages.SetupFormName);
      cf.button1.Text = LocalizeStrings.Get((int)LocalizedMessages.btn1);
      cf.button2.Text = LocalizeStrings.Get((int)LocalizedMessages.btn2);
      // Display Plugin Version
      cf.VarVersion.Text = Assembly.GetExecutingAssembly().GetName().Version.ToString();
      cf.VarVersion.Text = cf.VarVersion.Text.Substring(0, 3);

      if (cf.ShowDialog() == System.Windows.Forms.DialogResult.OK)
      {
        // add control for Picture Name and Directory
        if (ControlPictureName() && ControlDirectory() && ControlExefile() && ControlVirtualKeyboard() && ControlRestartPlayer() && ControlRunAfterPreviousExited())
        {
          // case when hit Save on MultiShortcut plugin and hit Cancel on MP main config
          // Then, I'm sure Config is saved.
          XmlConfig.WriteXmlConfig("MultiShortcut", m_Name, "pluginid", m_ID);
          XmlConfig.WriteXmlConfig("MultiShortcut", m_Name, "handlempwindow", m_HandleMPWindow ? 0 : 1);
          XmlConfig.WriteXmlConfig("MultiShortcut", m_Name, "caption", m_Caption);
          XmlConfig.WriteXmlConfig("MultiShortcut", m_Name, "buttonimage", m_ButtonImg);
          XmlConfig.WriteXmlConfig("MultiShortcut", m_Name, "buttonimagefocus", m_ButtonImgF);
          XmlConfig.WriteXmlConfig("MultiShortcut", m_Name, "picture", m_Picture);
          XmlConfig.WriteXmlConfig("MultiShortcut", m_Name, "menuhidden", m_MenuHidden);
          XmlConfig.WriteXmlConfig("MultiShortcut", m_Name, "PreDirectory", m_PreDirectory);
          XmlConfig.WriteXmlConfig("MultiShortcut", m_Name, "PreExefile", m_PreExeFile);
          XmlConfig.WriteXmlConfig("MultiShortcut", m_Name, "PreArguments", m_PreArguments);
          XmlConfig.WriteXmlConfig("MultiShortcut", m_Name, "PreUseVirtualKeyboard", m_PreUseVirtualKeyboard);
          XmlConfig.WriteXmlConfig("MultiShortcut", m_Name, "PreUsePassword", m_PreUsePassword);
          XmlConfig.WriteXmlConfig("MultiShortcut", m_Name, "PreReplaceArguments", m_PreReplaceArguments);
          XmlConfig.WriteXmlConfig("MultiShortcut", m_Name, "PreClearProperties", m_PreClearProperties);
          XmlConfig.WriteXmlConfig("MultiShortcut", m_Name, "directory", m_Directory);
          XmlConfig.WriteXmlConfig("MultiShortcut", m_Name, "exefile", m_ExeFile);
          XmlConfig.WriteXmlConfig("MultiShortcut", m_Name, "arguments", m_Arguments);
          XmlConfig.WriteXmlConfig("MultiShortcut", m_Name, "UseVirtualKeyboard", m_UseVirtualKeyboard);
          XmlConfig.WriteXmlConfig("MultiShortcut", m_Name, "UsePassword", m_UsePassword);
          XmlConfig.WriteXmlConfig("MultiShortcut", m_Name, "ReplaceArguments", m_ReplaceArguments);
          XmlConfig.WriteXmlConfig("MultiShortcut", m_Name, "ClearProperties", m_ClearProperties);
          XmlConfig.WriteXmlConfig("MultiShortcut", m_Name, "RunAfterPreviousExited", m_RunAfterPreviousExited);
          XmlConfig.WriteXmlConfig("MultiShortcut", m_Name, "PostDirectory", m_PostDirectory);
          XmlConfig.WriteXmlConfig("MultiShortcut", m_Name, "PostExefile", m_PostExeFile);
          XmlConfig.WriteXmlConfig("MultiShortcut", m_Name, "PostArguments", m_PostArguments);
          XmlConfig.WriteXmlConfig("MultiShortcut", m_Name, "PostUseVirtualKeyboard", m_PostUseVirtualKeyboard);
          XmlConfig.WriteXmlConfig("MultiShortcut", m_Name, "PostUsePassword", m_PostUsePassword);
          XmlConfig.WriteXmlConfig("MultiShortcut", m_Name, "PostReplaceArguments", m_PostReplaceArguments);
          XmlConfig.WriteXmlConfig("MultiShortcut", m_Name, "PostClearProperties", m_PostClearProperties);
          XmlConfig.WriteXmlConfig("MultiShortcut", m_Name, "PostRunAfterPreviousExited", m_PostRunAfterPreviousExited);
          XmlConfig.WriteXmlConfig("MultiShortcut", m_Name, "RestartMP", m_RestartMP);
          XmlConfig.WriteXmlConfig("MultiShortcut", m_Name, "StopPlayer", m_StopPlayer);
          XmlConfig.WriteXmlConfig("MultiShortcut", m_Name, "RestartPlayer", m_RestartPlayer);

          // case when hit Save on MultiShortcut plugin and hit Save on MP main config.
          // In this case, pluginid is stored before (for static ID) with MP xmlwrite. 
          // MultiShortcut.xml created with XmlConfig is erased by pluginid when hit Save on MP main config
          // (at least, the first time Config is saved).
          // That's why store with MP xmlwrite is needed for all variables.
          using (MediaPortal.Profile.Settings xmlwrite = new MediaPortal.Profile.Settings(MediaPortal.Configuration.Config.GetFile(MediaPortal.Configuration.Config.Dir.Config, "MultiShortcut.xml")))
          {
            xmlwrite.SetValue(m_Name, "pluginid", m_ID);
            xmlwrite.SetValue(m_Name, "handlempwindow", m_HandleMPWindow ? 0 : 1);
            xmlwrite.SetValue(m_Name, "caption", m_Caption);
            xmlwrite.SetValue(m_Name, "buttonimage", m_ButtonImg);
            xmlwrite.SetValue(m_Name, "buttonimagefocus", m_ButtonImgF);
            xmlwrite.SetValue(m_Name, "picture", m_Picture);
            xmlwrite.SetValueAsBool(m_Name, "menuhidden", m_MenuHidden);
            xmlwrite.SetValue(m_Name, "PreDirectory", m_PreDirectory);
            xmlwrite.SetValue(m_Name, "PreExefile", m_PreExeFile);
            xmlwrite.SetValue(m_Name, "PreArguments", m_PreArguments);
            xmlwrite.SetValueAsBool(m_Name, "PreUseVirtualKeyboard", m_PreUseVirtualKeyboard);
            xmlwrite.SetValueAsBool(m_Name, "PreUsePassword", m_PreUsePassword);
            xmlwrite.SetValueAsBool(m_Name, "PreReplaceArguments", m_PreReplaceArguments);
            xmlwrite.SetValueAsBool(m_Name, "PreClearProperties", m_PreClearProperties);
            xmlwrite.SetValue(m_Name, "directory", m_Directory);
            xmlwrite.SetValue(m_Name, "exefile", m_ExeFile);
            xmlwrite.SetValue(m_Name, "arguments", m_Arguments);
            xmlwrite.SetValueAsBool(m_Name, "UseVirtualKeyboard", m_UseVirtualKeyboard);
            xmlwrite.SetValueAsBool(m_Name, "UsePassword", m_UsePassword);
            xmlwrite.SetValueAsBool(m_Name, "ReplaceArguments", m_ReplaceArguments);
            xmlwrite.SetValueAsBool(m_Name, "ClearProperties", m_ClearProperties);
            xmlwrite.SetValueAsBool(m_Name, "RunAfterPreviousExited", m_RunAfterPreviousExited);
            xmlwrite.SetValue(m_Name, "PostDirectory", m_PostDirectory);
            xmlwrite.SetValue(m_Name, "PostExefile", m_PostExeFile);
            xmlwrite.SetValue(m_Name, "PostArguments", m_PostArguments);
            xmlwrite.SetValueAsBool(m_Name, "PostUseVirtualKeyboard", m_PostUseVirtualKeyboard);
            xmlwrite.SetValueAsBool(m_Name, "PostUsePassword", m_PostUsePassword);
            xmlwrite.SetValueAsBool(m_Name, "PostReplaceArguments", m_PostReplaceArguments);
            xmlwrite.SetValueAsBool(m_Name, "PostClearProperties", m_PostClearProperties);
            xmlwrite.SetValueAsBool(m_Name, "PostRunAfterPreviousExited", m_PostRunAfterPreviousExited);
            xmlwrite.SetValueAsBool(m_Name, "RestartMP", m_RestartMP);
            xmlwrite.SetValueAsBool(m_Name, "StopPlayer", m_StopPlayer);
            xmlwrite.SetValueAsBool(m_Name, "RestartPlayer", m_RestartPlayer);
          }
        }
        else
        {
          ShowPlugin();
        }
      }
    }

    // Controls for Picture Name
    public bool ControlPictureName()
    {
      // If user wrote Picture Name then must begin with "hover_" 
      if (m_Picture != String.Empty)
      {
        int length_picture = m_Picture.Length;
        if (length_picture < 6 || m_Picture.Substring(0, 6) != "hover_")
        {
          // MessageBox.Show("Picture name must begin with \"hover_\"");
          MessageBox.Show(LocalizeStrings.Get((int)LocalizedMessages.msgbox1));
          return false;
        }
        // Need to know what is the used skin 
        MediaPortal.Profile.Settings s = new MediaPortal.Profile.Settings(MediaPortal.Configuration.Config.GetFile(MediaPortal.Configuration.Config.Dir.Config, "MediaPortal.xml"));
        string skin_name = s.GetValueAsString("skin", "name", string.Empty);
        string picture_path = MediaPortal.Configuration.Config.GetFolder(MediaPortal.Configuration.Config.Dir.Skin) + @"\" + skin_name + @"\Media\" + m_Picture;
        // if user didn't write .png extension, we add it automatically 
        bool png = m_Picture.EndsWith(".png");
        if (!png)
        {
          picture_path = picture_path + ".png";
        }
        // PNG file exist ? 
        if (!System.IO.File.Exists(picture_path))
        {
          // MessageBox.Show("PNG File not found : " + picture_path);
          MessageBox.Show(LocalizeStrings.Get((int)LocalizedMessages.msgbox2) + picture_path);
          return false;
        }
      }
      return true;
    }

    // Controls for Directory
    public bool ControlDirectory()
    {
      // If user wrote a Directory then, I control Directory exist 
      if (m_PreDirectory != String.Empty && !Directory.Exists(m_PreDirectory))
      {
        MessageBox.Show(LocalizeStrings.Get((int)LocalizedMessages.msgbox3) + m_PreDirectory);
        return false;
      }

      if (m_Directory != String.Empty && !Directory.Exists(m_Directory))
      {
        MessageBox.Show(LocalizeStrings.Get((int)LocalizedMessages.msgbox3) + m_Directory);
        return false;
      }

      if (m_PostDirectory != String.Empty && !Directory.Exists(m_PostDirectory))
      {
        MessageBox.Show(LocalizeStrings.Get((int)LocalizedMessages.msgbox3) + m_PostDirectory);
        return false;
      }

      return true;
    }

    // Controls for Exefile
    public bool ControlExefile()
    {
      // user must choose at least one Exefile 
      if (m_PreExeFile.Length == 0 && m_ExeFile.Length == 0 && m_PostExeFile.Length == 0)
      {
        MessageBox.Show(LocalizeStrings.Get((int)LocalizedMessages.msgbox5));
        return false;
      }

      // If user wrote an Exefile then, I control Exefile exist 
      if (m_PreExeFile != String.Empty && !File.Exists(m_PreExeFile))
      {
        MessageBox.Show(LocalizeStrings.Get((int)LocalizedMessages.msgbox4) + m_PreExeFile);
        return false;
      }

      if (m_ExeFile != String.Empty && !File.Exists(m_ExeFile))
      {
        MessageBox.Show(LocalizeStrings.Get((int)LocalizedMessages.msgbox4) + m_ExeFile);
        return false;
      }

      if (m_PostExeFile != String.Empty && !File.Exists(m_PostExeFile))
      {
        MessageBox.Show(LocalizeStrings.Get((int)LocalizedMessages.msgbox4) + m_PostExeFile);
        return false;
      }

      return true;
    }

    // Controls for Virtual Keyboard
    public bool ControlVirtualKeyboard()
    {
      // Virtual Keyboard should not be true if no exefile 
      if ((m_PreExeFile.Length == 0 && m_PreUseVirtualKeyboard) || (m_ExeFile.Length == 0 && m_UseVirtualKeyboard) || (m_PostExeFile.Length == 0 && m_PostUseVirtualKeyboard))
      {
        MessageBox.Show(LocalizeStrings.Get((int)LocalizedMessages.msgbox6));
        return false;
      }

      return true;
    }

    // Controls for Restart Player
    public bool ControlRestartPlayer()
    {
      // Restart Player should not be true if Restart MP or not Stop Player
      if (m_RestartPlayer && (m_RestartMP || !m_StopPlayer))
      {
        MessageBox.Show(LocalizeStrings.Get((int)LocalizedMessages.msgbox7));
        return false;
      }

      return true;
    }

    // Controls for running processes after another one (only for program 2 and program 3)
    public bool ControlRunAfterPreviousExited()
    {
      if (m_RunAfterPreviousExited && m_PreExeFile == String.Empty)
      {
        MessageBox.Show(LocalizeStrings.Get((int)LocalizedMessages.msgbox8));
        return false;
      }
      if (m_PostRunAfterPreviousExited && m_PreExeFile == String.Empty && (m_ExeFile == String.Empty || (m_ExeFile != String.Empty && m_RunAfterPreviousExited)))
      {
        MessageBox.Show(LocalizeStrings.Get((int)LocalizedMessages.msgbox8));
        return false;
      }

      return true;
    }

    #endregion

    #region GUIWindow

    public override int GetID
    {
      get { return m_ID; }
      set { }
    }

    public override bool Init()
    {
      return false;
    }

    // MP start Windows Plugin
    protected override void OnPageLoad()
    {
      // Virtual Keyboard
      m_PreVirtualKeyboardTextInput = String.Empty;
      m_VirtualKeyboardTextInput = String.Empty;
      m_PostVirtualKeyboardTextInput = String.Empty;
      m_PreVirtualKeyboardTextInput = UseVirtualKeyboard(m_PreUseVirtualKeyboard, m_PreUsePassword, m_PreVirtualKeyboardTextInput);
      m_VirtualKeyboardTextInput = UseVirtualKeyboard(m_UseVirtualKeyboard, m_UsePassword, m_VirtualKeyboardTextInput);
      m_PostVirtualKeyboardTextInput = UseVirtualKeyboard(m_PostUseVirtualKeyboard, m_PostUsePassword, m_PostVirtualKeyboardTextInput);

      // Stop MP Player
      if (m_StopPlayer && g_Player.Playing)
      {
        // Save what and how is played
        _CurrentPosition = g_Player.CurrentPosition;
        _FilePlayed = g_Player.CurrentFile;
        // Restart the Player is only available for MP internal Player without TV operation
        if (!g_Player.IsTV)
        {
          _PlayerNeedRestart = !g_Player.IsExternalPlayer;
        }
        // Finally, Stop
        g_Player.Stop();
      }

      // Windows Media Player can't be launched twice then close it before open it again
      string ProcessToClose = "wmplayer";
      if (m_PreExeFile.Contains(ProcessToClose) || m_ExeFile.Contains(ProcessToClose) || m_PostExeFile.Contains(ProcessToClose))
      {
        CloseProcess(ProcessToClose);
      }

      // Launch process for programs
      RunPrograms();

      // Go to previous Window
      GUIWindowManager.ShowPreviousWindow();
    }

    // use virtual keyboard before Run, if configured
    private string UseVirtualKeyboard(bool bUseVirtualKeyboard, bool bUsePassword, string sArguments)
    {
      if (bUseVirtualKeyboard)
      {
        VirtualKeyboard keyboard = (VirtualKeyboard)GUIWindowManager.GetWindow((int)GUIWindow.Window.WINDOW_VIRTUAL_KEYBOARD);
        if (keyboard != null)
        {
          keyboard.Reset();
          keyboard.Text = "";
          keyboard.Password = bUsePassword;
          keyboard.DoModal(GetID);
          // do it only if necessary
          if (keyboard.IsConfirmed && keyboard.Text.Length > 0)
          {
            sArguments = keyboard.Text;
          }
        }
      }

      return sArguments;
    }

    // Method for close a program
    private void CloseProcess(string sProcess)
    {
      // Close the process
      Process[] ProcessList = System.Diagnostics.Process.GetProcessesByName(sProcess);
      foreach (Process process in ProcessList)
      {
        process.CloseMainWindow();
      }
      // Need to wait until process ended (2 seconds max)
      int iCount = 0;
      while (ProcessList.Length > 0 && iCount <= 20)
      {
        ProcessList = System.Diagnostics.Process.GetProcessesByName(sProcess);
        Thread.Sleep(100);
        iCount++;
      }
      // More than 2 seconds ? Then kill it
      if (iCount > 20)
      {
        foreach (Process process in ProcessList)
        {
          process.Kill();
        }
      }
    }

    // Method for running programs
    private void RunPrograms()
    {
      // Define Process Infos
      ProcessStartInfo psI = new ProcessStartInfo(PluginName());
      Process newProcess = new Process();
      newProcess.StartInfo.UseShellExecute = true;
      newProcess.EnableRaisingEvents = true;

      // Pre-Processing
      string m_PreParametersRun = FillParametersRun(m_PreArguments, m_PreVirtualKeyboardTextInput, m_PreReplaceArguments, m_PreClearProperties);
      RunProgram(m_PreDirectory, m_PreExeFile, m_PreParametersRun, newProcess);

      // Execute
      if (m_RunAfterPreviousExited)
      {
        // differed treatment: wait for the previous one to be ended
        newProcess.WaitForExit();
      }

      string m_ParametersRun = FillParametersRun(m_Arguments, m_VirtualKeyboardTextInput, m_ReplaceArguments, m_ClearProperties);
      RunProgram(m_Directory, m_ExeFile, m_ParametersRun, newProcess);

      // Post-Processing
      if (m_PostRunAfterPreviousExited)
      {
        // differed treatment: wait for the previous one to be ended
        newProcess.WaitForExit();
      }

      string m_PostParametersRun = FillParametersRun(m_PostArguments, m_PostVirtualKeyboardTextInput, m_PostReplaceArguments, m_PostClearProperties);
      RunProgram(m_PostDirectory, m_PostExeFile, m_PostParametersRun, newProcess);

      // Restart MP or Restore MP Window if needed
      newProcess.Exited += new EventHandler(newProcess_Exited);
    }

    // Return a string for Parameters run programs, it can be 1)+3) or 2)+3)
    // 1) Arguments filled in the configuration.
    // 2) Arguments replaced by external call.
    // 3) Arguments filled in the Virtual Keyboard.
    private string FillParametersRun(string sArguments, string sVirtualKeyboardTextInput, bool bReplaceArguments, bool bClearProperties)
    {
      string ParametersRun = sArguments;
      // ReplaceArguments is needed
      if (bReplaceArguments)
      {
        List<string> guiproperties = new List<string>();

        // Construct Array and loop inside
        string[] sArrayParametersRun = ParametersRun.Split(' ');
        int iIndex = 0;
        foreach (string aString in sArrayParametersRun)
        {
          // Do we have a need to be replaced one ?
          if (aString.StartsWith("#"))
          {
            // For sure then, try to recover its value
            sArrayParametersRun[iIndex] = GUIPropertyManager.GetProperty(aString);
            // Add it to the list for removal
            guiproperties.Add(aString);
          }
          iIndex++;
        }

        // Now, replace ParametersRun by the eventually modified Array
        StringBuilder builder = new StringBuilder();
        foreach (string aString in sArrayParametersRun)
        {
          if (aString != null)
          {
            builder.Append(aString);
            builder.Append(' ');
          }
        }
        // But, don't need to keep latest blank
        if (builder.Length > 0)
        {
          builder.Remove(builder.Length - 1, 1);
        }

        ParametersRun = builder.ToString();

        if (bClearProperties)
        {
          foreach (string aString in guiproperties)
          {
            // Clear the property
            GUIPropertyManager.SetProperty(aString, " ");
          }
        }
      }

      // Add eventual VirtualKeyboardText
      ParametersRun = ParametersRun + sVirtualKeyboardTextInput;

      // And Voila.
      return ParametersRun;
    }

    // Run a program
    private void RunProgram(String sDirectory, String sExeFile, String sArguments, Process newProcess)
    {
      if (sExeFile != String.Empty)
      {
        SetDirectory(sDirectory);
        newProcess.StartInfo.FileName = sExeFile;
        newProcess.StartInfo.Arguments = sArguments;
        StartProcess(newProcess);
      }
    }

    // set directory before Start
    private void SetDirectory(string sDirectory)
    {
      if (sDirectory.Length > 0)
      {
        Directory.SetCurrentDirectory(sDirectory);
      }
    }

    // Start the Process
    private void StartProcess(Process newProcess)
    {
      try
      {
        if (newProcess.Start())
        {
          HideMPWidow();
        }
      }
      catch (Exception e)
      {
        throw e;
      }
    }

    // Hide MP Window and disable mediaportal input devices
    private void HideMPWidow()
    {
      if (m_HandleMPWindow && !_MPWindowHidden)
      {
        // disable mediaportal input devices
        MediaPortal.InputDevices.InputDevices.Stop();
        // Hide MP Window
        m_MP_WindowHWND = FindWindow("MediaPortal - ");
        if (m_MP_WindowHWND > 0)
        {
          Win32Wrapper.ShowWindow(m_MP_WindowHWND, Win32Wrapper.SW_HIDE);
          _MPWindowHidden = true;
        }
        // Specific for our version
        else
        {
          m_MP_WindowHWND = FindWindow("UNOFFICIAL Version Spéciale fr MediaPortal - ");
          if (m_MP_WindowHWND > 0)
          {
            Win32Wrapper.ShowWindow(m_MP_WindowHWND, Win32Wrapper.SW_HIDE);
            _MPWindowHidden = true;
          }
        }
      }
    }

    // Search if application exist with FindWindow
    private int FindWindow(String sWind)
    {
      int iWind = 0;
      iWind = Win32Wrapper.FindWindow(null, sWind);
      return iWind;
    }

    // Up to 3 launchs are finished
    void newProcess_Exited(object sender, EventArgs e)
    {
      // Possible Restart MP
      if (m_RestartMP)
      {
        // Define Process Infos
        ProcessStartInfo psI = new ProcessStartInfo(PluginName());
        Process newProcess = new Process();
        newProcess.StartInfo.UseShellExecute = true;
        newProcess.EnableRaisingEvents = false;
        RunProgram(_InstalledMPFolder, _InstalledMPFolder + "restart.vbs", "", newProcess);
      }

      // Restore MP Window and enable mediaportal input devices
      if (_MPWindowHidden)
      {
        // enable mediaportal input devices
        MediaPortal.InputDevices.InputDevices.Init();
        // Restore MP Window
        Win32Wrapper.ShowWindow(m_MP_WindowHWND, Win32Wrapper.SW_SHOWDEFAULT);
        // next two lines not yet need.
        // Thread.Sleep(2000);
        //  Win32Wrapper.SetWindowPos(newProcess.MainWindowHandle, Win32Wrapper.HWND_TOPMOST, 0, 0, 0, 0, Win32Wrapper.SWP_NOSIZE | Win32Wrapper.SWP_NOMOVE);

        _MPWindowHidden = false;
      }

      // Extra Ball Pinball (Same Player Play Again :-D)
      if (m_RestartPlayer && _PlayerNeedRestart)
      {
        // Restart MP Player
        g_Player.Play(_FilePlayed);
        // Posit where it was the last time
        g_Player.SeekAbsolute(_CurrentPosition);
      }
    }

    #endregion

    #region IShowPlugin Members

    public bool ShowDefaultHome()
    {
      return true;
    }

    #endregion
  }

  #region ConfigWrapper

  internal class ConfigWrapper
  {
    MultiShortcut m_MS = null;

    public ConfigWrapper(MultiShortcut ms)
    {
      m_MS = ms;
    }

    #region [Category("General")]
    [LocalizedCategory("9"), LocalizedDisplayName("10")]
    public int PluginID
    {
      get { return m_MS.m_ID; }
      set { m_MS.m_ID = value; }
    }

    [LocalizedCategory("9"), LocalizedDisplayName("3")]
    public bool HideMPWhileExecuting
    {
      get { return m_MS.m_HandleMPWindow; }
      set { m_MS.m_HandleMPWindow = value; }
    }

    [LocalizedCategory("9"), LocalizedDisplayName("28")]
    public bool RestartMP
    {
      get { return m_MS.m_RestartMP; }
      set { m_MS.m_RestartMP = value; }
    }

    [LocalizedCategory("9"), LocalizedDisplayName("29")]
    public bool StopPlayer
    {
      get { return m_MS.m_StopPlayer; }
      set { m_MS.m_StopPlayer = value; }
    }

    [LocalizedCategory("9"), LocalizedDisplayName("30")]
    public bool RestartPlayer
    {
      get { return m_MS.m_RestartPlayer; }
      set { m_MS.m_RestartPlayer = value; }
    }

    #endregion

    #region [Category("Homescreen")]
    [LocalizedCategory("4"), LocalizedDisplayName("8")]
    public string ButtonCaption
    {
      get { return m_MS.m_Caption; }
      set { m_MS.m_Caption = value; }
    }

    [LocalizedCategory("4"), LocalizedDisplayName("6")]
    public string ButtonImage
    {
      get { return m_MS.m_ButtonImg; }
      set { m_MS.m_ButtonImg = value; }
    }

    [LocalizedCategory("4"), LocalizedDisplayName("7")]
    public string ButtonImageFocus
    {
      get { return m_MS.m_ButtonImgF; }
      set { m_MS.m_ButtonImgF = value; }
    }

    [LocalizedCategory("4"), LocalizedDisplayName("5")]
    public string Picture
    {
      get { return m_MS.m_Picture; }
      set { m_MS.m_Picture = value; }
    }

    [LocalizedCategory("4"), LocalizedDisplayName("34")]
    public bool MenuHidden
    {
      get { return m_MS.m_MenuHidden; }
      set { m_MS.m_MenuHidden = value; }
    }
    #endregion

    #region [Category("Pre-Processing")]
    [LocalizedCategory("23"), LocalizedDisplayName("20")]
    public string PreDirectory
    {
      get { return m_MS.m_PreDirectory; }
      set { m_MS.m_PreDirectory = value; }
    }

    [LocalizedCategory("23"), LocalizedDisplayName("1")]
    public string PreExefile
    {
      get { return m_MS.m_PreExeFile; }
      set { m_MS.m_PreExeFile = value; }
    }

    [LocalizedCategory("23"), LocalizedDisplayName("2")]
    public string PreArguments
    {
      get { return m_MS.m_PreArguments; }
      set { m_MS.m_PreArguments = value; }
    }

    [LocalizedCategory("23"), LocalizedDisplayName("22")]
    public bool PreUseVirtualKeyboard
    {
      get { return m_MS.m_PreUseVirtualKeyboard; }
      set { m_MS.m_PreUseVirtualKeyboard = value; }
    }

    [LocalizedCategory("23"), LocalizedDisplayName("32")]
    public bool PreUsePassword
    {
      get { return m_MS.m_PreUsePassword; }
      set { m_MS.m_PreUsePassword = value; }
    }

    [LocalizedCategory("23"), LocalizedDisplayName("33")]
    public bool PreReplaceArguments
    {
      get { return m_MS.m_PreReplaceArguments; }
      set { m_MS.m_PreReplaceArguments = value; }
    }

    [LocalizedCategory("23"), LocalizedDisplayName("35")]
    public bool PreClearProperties
    {
      get { return m_MS.m_PreClearProperties; }
      set { m_MS.m_PreClearProperties = value; }
    }
    #endregion

    #region [Category("Program")]
    [LocalizedCategory("0"), LocalizedDisplayName("20")]
    public string Directory
    {
      get { return m_MS.m_Directory; }
      set { m_MS.m_Directory = value; }
    }

    [LocalizedCategory("0"), LocalizedDisplayName("1")]
    public string Exefile
    {
      get { return m_MS.m_ExeFile; }
      set { m_MS.m_ExeFile = value; }
    }

    [LocalizedCategory("0"), LocalizedDisplayName("2")]
    public string Arguments
    {
      get { return m_MS.m_Arguments; }
      set { m_MS.m_Arguments = value; }
    }

    [LocalizedCategory("0"), LocalizedDisplayName("22")]
    public bool UseVirtualKeyboard
    {
      get { return m_MS.m_UseVirtualKeyboard; }
      set { m_MS.m_UseVirtualKeyboard = value; }
    }

    [LocalizedCategory("0"), LocalizedDisplayName("32")]
    public bool UsePassword
    {
      get { return m_MS.m_UsePassword; }
      set { m_MS.m_UsePassword = value; }
    }

    [LocalizedCategory("0"), LocalizedDisplayName("33")]
    public bool ReplaceArguments
    {
      get { return m_MS.m_ReplaceArguments; }
      set { m_MS.m_ReplaceArguments = value; }
    }

    [LocalizedCategory("0"), LocalizedDisplayName("35")]
    public bool ClearProperties
    {
      get { return m_MS.m_ClearProperties; }
      set { m_MS.m_ClearProperties = value; }
    }

    [LocalizedCategory("0"), LocalizedDisplayName("37")]
    public bool RunAfterPreviousExited
    {
      get { return m_MS.m_RunAfterPreviousExited; }
      set { m_MS.m_RunAfterPreviousExited = value; }
    }
    #endregion

    #region [Category("Post-Processing")]
    [LocalizedCategory("24"), LocalizedDisplayName("20")]
    public string PostDirectory
    {
      get { return m_MS.m_PostDirectory; }
      set { m_MS.m_PostDirectory = value; }
    }

    [LocalizedCategory("24"), LocalizedDisplayName("1")]
    public string PostExefile
    {
      get { return m_MS.m_PostExeFile; }
      set { m_MS.m_PostExeFile = value; }
    }

    [LocalizedCategory("24"), LocalizedDisplayName("2")]
    public string PostArguments
    {
      get { return m_MS.m_PostArguments; }
      set { m_MS.m_PostArguments = value; }
    }

    [LocalizedCategory("24"), LocalizedDisplayName("22")]
    public bool PostUseVirtualKeyboard
    {
      get { return m_MS.m_PostUseVirtualKeyboard; }
      set { m_MS.m_PostUseVirtualKeyboard = value; }
    }

    [LocalizedCategory("24"), LocalizedDisplayName("32")]
    public bool PostUsePassword
    {
      get { return m_MS.m_PostUsePassword; }
      set { m_MS.m_PostUsePassword = value; }
    }

    [LocalizedCategory("24"), LocalizedDisplayName("33")]
    public bool PostReplaceArguments
    {
      get { return m_MS.m_PostReplaceArguments; }
      set { m_MS.m_PostReplaceArguments = value; }
    }

    [LocalizedCategory("24"), LocalizedDisplayName("35")]
    public bool PostClearProperties
    {
      get { return m_MS.m_PostClearProperties; }
      set { m_MS.m_PostClearProperties = value; }
    }

    [LocalizedCategory("24"), LocalizedDisplayName("37")]
    public bool PostRunAfterPreviousExited
    {
      get { return m_MS.m_PostRunAfterPreviousExited; }
      set { m_MS.m_PostRunAfterPreviousExited = value; }
    }
    #endregion
  }
  #endregion

  #region Win32Wrapper
  internal class Win32Wrapper
  {
    public const int GWL_STYLE = -16;
    public const int GWL_EXSTYLE = -20;

    public const uint SWP_NOSIZE = 0x0001;
    public const uint SWP_NOMOVE = 0x0002;
    public const uint SWP_NOZORDER = 0x0004;
    public const uint SWP_NOREDRAW = 0x0008;
    public const uint SWP_NOACTIVATE = 0x0010;
    public const uint SWP_FRAMECHANGED = 0x0020;
    public const uint SWP_SHOWWINDOW = 0x0040;
    public const uint SWP_HIDEWINDOW = 0x0080;
    public const uint SWP_NOCOPYBITS = 0x0100;
    public const uint SWP_NOOWNERZORDER = 0x0200;
    public const uint SWP_NOSENDCHANGING = 0x0400;
    public const int SW_HIDE = 0;
    public const int SW_RESTORE = 9;
    public const int SW_SHOWDEFAULT = 10;

    public const int HWND_TOPMOST = -1;

    [DllImport("User32", ExactSpelling = true)]
    public static extern int SetWindowPos(IntPtr hWnd, int hWndInsertAfter,
        int x, int y, int cx, int cy, uint uFlags);

    public const int WM_SYSCOMMAND = 0x0112;
    public const int BM_CLICK = 0x00F5;



    [DllImport("user32.dll")]
    public static extern int FindWindow(
                      string lpClassName,  // class name 
                      string lpWindowName  // window name 
                      );

    [DllImport("User32", EntryPoint = "SetForegroundWindow")]
    public static extern bool SetForegroundWindow(int hWnd);

    [DllImport("User32", ExactSpelling = true)]
    public static extern bool ShowWindow(int hWnd, int nCmdShow);

  }
  #endregion

}
