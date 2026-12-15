#region Copyright (C) 2005-2007 Team MediaPortal

/* 
 *	Copyright (C) 2005-2007 Team MediaPortal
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

using System;
using System.IO;
using System.Globalization;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Xml;
using MediaPortal.GUI;
using MediaPortal.GUI.Library;
using MediaPortal.Util;
using MediaPortal.Configuration;
using MediaPortal.Localisation;

namespace MediaPortal.MultiShortcut
{
  /// <summary>
  /// Enumerations of all Configuration Messages
  /// </summary>
  public enum LocalizedMessages
  {
    /// <summary>
    /// Program
    /// </summary>
    Program = 0,
    /// <summary>
    /// Exefile
    /// </summary>
    Exefile = 1,
    /// <summary>
    /// Arguments
    /// </summary>
    Arguments = 2,
    /// <summary>
    /// HideMPWhileExecuting
    /// </summary>
    HideMPWhileExecuting = 3,
    /// <summary>
    /// Homescreen
    /// </summary>
    Homescreen = 4,
    /// <summary>
    /// Picture
    /// </summary>
    Picture = 5,
    /// <summary>
    /// ButtonImage
    /// </summary>
    ButtonImage = 6,
    /// <summary>
    /// ButtonImageFocus
    /// </summary>
    ButtonImageFocus = 7,
    /// <summary>
    /// ButtonCaption
    /// </summary>
    ButtonCaption = 8,
    /// <summary>
    /// Plugin_ID
    /// </summary>
    Plugin_ID = 9,
    /// <summary>
    /// PluginID
    /// </summary>
    PluginID = 10,
    /// <summary>
    /// SetupFormName
    /// </summary>
    SetupFormName = 11,
    /// <summary>
    /// Description
    /// </summary>
    Description = 12,
    /// <summary>
    /// button1
    /// </summary>
    btn1 = 13,
    /// <summary>
    /// button2
    /// </summary>
    btn2 = 14,
    /// <summary>
    /// -no name-
    /// </summary>
    noname = 15,
    /// <summary>
    /// Picture name must begin with "hover_"
    /// </summary>
    msgbox1 = 16,
    /// <summary>
    /// PNG File not found
    /// </summary>
    msgbox2 = 17,
    /// <summary>
    /// Could not start program
    /// </summary>
    dlg1 = 18,
    /// <summary>
    /// ConfigSection
    /// </summary>
    dlg2 = 19,
    /// <summary>
    /// Directory
    /// </summary>
    Directory = 20,
    /// <summary>
    /// Directory doesn't exist
    /// </summary>
    msgbox3 = 21,
    /// <summary>
    /// ExeFile doesn't exist
    /// </summary>
    msgbox4 = 25,
    /// <summary>
    /// You have to fill at least one ExeFile
    /// </summary>
    msgbox5 = 26,
    /// <summary>
    /// Virtual Directory should not be true if no exefile filled
    /// </summary>
    msgbox6 = 27,
    /// Restart Player is not possible with Restart MP or, without Stop Player
    /// </summary>
    msgbox7 = 31,
    /// No program launch defined before !
    /// </summary>
    msgbox8 = 36
  }

  /// <summary>
  /// This class will hold all text used in the application
  /// The text is loaded for the current language from
  /// the file language/[language]/strings.xml
  /// </summary>
  public class LocalizeStrings
  {
    #region Variables
    static LocalisationProvider _stringProvider;
    static Dictionary<string, string> _cultures;
    static string[] _languages;
    #endregion

    #region Constructors/Destructors
    /// <summary>
    /// singleton. Dont allow any instance of this class
    /// </summary>
    private LocalizeStrings()
    {
    }

    /// <summary>
    /// Dispose
    /// </summary>
    static public void Dispose()
    {
      if (_stringProvider != null)
        _stringProvider.Dispose();
    }
    #endregion

    #region Public Methods
    /// <summary>
    /// Public method to load the text from a strings/xml file into memory
    /// </summary>
    /// <param name="language">Language</param>
    /// <returns>
    /// true when text is loaded
    /// false when it was unable to load the text
    /// </returns>
    //[Obsolete("This method has changed", true)]
    static public bool Load(string language)
    {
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

      bool isPrefixEnabled = true;

      using (MediaPortal.Profile.Settings reader = new MediaPortal.Profile.Settings(MediaPortal.Configuration.Config.GetFile(MediaPortal.Configuration.Config.Dir.Config, "MediaPortal.xml")))
        isPrefixEnabled = reader.GetValueAsBool(XMLMPLanguageSection, "myprefix", true);

      string directory = MediaPortal.Configuration.Config.GetSubFolder(MediaPortal.Configuration.Config.Dir.Language, "MultiShortcut");
      string cultureName = null;
      if (language != null)
        cultureName = GetCultureName(language);

      Log.Info("MultiShortcut: Loading localised Strings - Path: {0} Culture: {1}  Language: {2} Prefix: {3}", directory, cultureName, language, isPrefixEnabled);

      _stringProvider = new LocalisationProvider(directory, cultureName, isPrefixEnabled);

      return true;
    }

    /// <summary>
    /// Retrieves the current language
    /// </summary>
    /// <returns></returns>
    static public string CurrentLanguage()
    {
      if (_stringProvider == null)
        Load(null);

      return _stringProvider.CurrentLanguage.EnglishName;
    }

    /// <summary>
    /// Changes the current lagnuage
    /// </summary>
    /// <param name="language">New Language</param>
    static public void ChangeLanguage(string language)
    {
      if (_stringProvider == null)
        Load(language);
      else
        _stringProvider.ChangeLanguage(GetCultureName(language));
    }

    /// <summary>
    /// Get the translation for a given id and format the sting with
    /// the given parameters
    /// </summary>
    /// <param name="dwCode">id of text</param>
    /// <param name="parameters">parameters used in the formating</param>
    /// <returns>
    /// string containing the translated text
    /// </returns>
    static public string Get(int dwCode, object[] parameters)
    {
      if (_stringProvider == null)
        Load(null);

      string translation = _stringProvider.GetString("unmapped", dwCode);
      // if parameters or the translation is null, return the translation.
      if ((translation == null) || (parameters == null))
      {
        return translation;
      }
      // return the formatted string. If formatting fails, log the error
      // and return the unformatted string.
      try
      {
        return String.Format(translation, parameters);
      }
      catch (System.FormatException e)
      {
        Log.Error("Error formatting translation with id {0}", dwCode);
        Log.Error("Unformatted translation: {0}", translation);
        Log.Error(e);
        return translation;
      }
    }

    /// <summary>
    /// Get the translation for a given id
    /// </summary>
    /// <param name="dwCode">id of text</param>
    /// <returns>
    /// string containing the translated text
    /// </returns>
    static public string Get(int dwCode)
    {
      if (_stringProvider == null)
        Load(null);

      string translation = _stringProvider.GetString("unmapped", dwCode);

      if (translation == null)
      {
        Log.Error("No translation found for id {0}", dwCode);
        return String.Empty;
      }

      return translation;
    }

    /// <summary>
    /// Localize a label
    /// </summary>
    /// <param name="strLabel">Label</param>
    static public void LocalizeLabel(ref string strLabel)
    {
      if (_stringProvider == null)
        Load(null);

      if (strLabel == null) strLabel = String.Empty;
      if (strLabel == "-") strLabel = "";
      if (strLabel == "") return;
      // This can't be a valid string code if the first character isn't a number.
      // This check will save us from catching unnecessary exceptions.
      if (!char.IsNumber(strLabel, 0))
        return;

      int dwLabelID;

      try
      {
        dwLabelID = System.Int32.Parse(strLabel);
      }
      catch (FormatException e)
      {
        Log.Error(e);
        strLabel = String.Empty;
        return;
      }

      strLabel = _stringProvider.GetString("unmapped", dwLabelID);
      if (strLabel == null)
      {
        Log.Error("No translation found for id {0}", dwLabelID);
        strLabel = String.Empty;
      }
    }

    /// <summary>
    /// Retrieves if the local is supported
    /// </summary>
    /// <returns>Name of the supported local</returns>
    public static string LocalSupported()
    {
      if (_stringProvider == null)
        Load(null);

      CultureInfo culture = _stringProvider.GetBestLanguage();

      return culture.EnglishName;
    }

    /// <summary>
    /// Retrieves an array with the supported languages
    /// </summary>
    /// <returns>Array with the supported languages</returns>
    public static string[] SupportedLanguages()
    {
      if (_languages == null)
      {
        if (_stringProvider == null)
          Load(null);

        CultureInfo[] cultures = _stringProvider.AvailableLanguages();

        SortedList sortedLanguages = new SortedList();
        foreach (CultureInfo culture in cultures)
          sortedLanguages.Add(culture.EnglishName, culture.EnglishName);

        _languages = new string[sortedLanguages.Count];

        for (int i = 0; i < sortedLanguages.Count; i++)
        {
          _languages[i] = (string)sortedLanguages.GetByIndex(i);
        }
      }

      return _languages;
    }

    /// <summary>
    /// Retrieves the name of the culture
    /// </summary>
    /// <param name="language">Language</param>
    /// <returns>Culture</returns>
    public static string GetCultureName(string language)
    {
      if (_cultures == null)
      {
        _cultures = new Dictionary<string, string>();

        CultureInfo[] cultureList = CultureInfo.GetCultures(CultureTypes.AllCultures);

        for (int i = 0; i < cultureList.Length; i++)
        {
          _cultures[cultureList[i].EnglishName] = cultureList[i].Name;
        }
      }
      string cultures = null;
      if (_cultures.TryGetValue(language, out cultures))
      {
        return cultures;
      }

      return null;
    }

    #endregion
  }
}
