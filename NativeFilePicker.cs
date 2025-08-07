using System;
using System.Runtime.InteropServices;
using UnityEngine;

public class NativeFilePicker : MonoBehaviour
{
    // Import des fonctions Windows API
    [DllImport("comdlg32.dll", SetLastError = true, CharSet = CharSet.Auto)]
    private static extern IntPtr GetOpenFileName([In, Out] OpenFileName ofn);

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
    public class OpenFileName
    {
        public int lStructSize = Marshal.SizeOf(typeof(OpenFileName));
        public IntPtr hwndOwner = IntPtr.Zero;
        public IntPtr hInstance = IntPtr.Zero;
        public string lpstrFilter;
        public string lpstrCustomFilter;
        public int nMaxCustFilter;
        public int nFilterIndex;
        public string lpstrFile;
        public int nMaxFile;
        public string lpstrFileTitle;
        public int nMaxFileTitle;
        public string lpstrInitialDir;
        public string lpstrTitle;
        public int Flags;
        public short nFileOffset;
        public short nFileExtension;
        public string lpstrDefExt;
        public IntPtr lCustData;
        public IntPtr lpfnHook;
        public string lpTemplateName;
    }

    public static string OpenFileDialog(string title, string filter)
    {
        try
        {
            OpenFileName ofn = new OpenFileName();
            ofn.lpstrTitle = title;
            ofn.lpstrFilter = filter;
            ofn.lpstrFile = new string(new char[256]);
            ofn.nMaxFile = ofn.lpstrFile.Length;
            ofn.Flags = 0x00080000 | 0x00001000 | 0x00000800 | 0x00000002;

            if (GetOpenFileName(ofn) != IntPtr.Zero)
            {
                return ofn.lpstrFile;
            }
        }
        catch (Exception e)
        {
            Debug.LogError("Erreur lors de l'ouverture du file picker: " + e.Message);
        }

        return "";
    }

    public static string OpenImageDialog()
    {
        return OpenFileDialog("Sélectionner une image", "Images (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp|Tous les fichiers (*.*)|*.*");
    }

    public static string Open3DModelDialog()
    {
        return OpenFileDialog("Sélectionner un modèle 3D", "Modèles 3D (*.glb;*.gltf;*.obj;*.fbx)|*.glb;*.gltf;*.obj;*.fbx|Tous les fichiers (*.*)|*.*");
    }
} 