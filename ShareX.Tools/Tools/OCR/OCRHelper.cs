#region License Information (GPL v3)

/*
    SGSS Screen Capture - Screen capture and productivity tool
    Copyright (c) 2026 SGSS

    This program is free software; you can redistribute it and/or
    modify it under the terms of the GNU General Public License
    as published by the Free Software Foundation; either version 2
    of the License, or (at your option) any later version.

    This program is distributed in the hope that it will be useful,
    but WITHOUT ANY WARRANTY; without even the implied warranty of
    MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
    GNU General Public License for more details.

    You should have received a copy of the GNU General Public License
    along with this program; if not, write to the Free Software
    Foundation, Inc., 51 Franklin Street, Fifth Floor, Boston, MA  02110-1301, USA.

    Optionally you can also view the license at <http://www.gnu.org/licenses/>.
*/

#endregion License Information (GPL v3)

using ShareX.OCR;
using Bitmap = SkiaSharp.SKBitmap;

namespace ShareX.Tools;

public static class OCRHelper
{
    public static Task<OCRResult> Recognize(Bitmap bitmap)
    {
        return Task.Run(() => PaddleOCREngine.Shared.Recognize(bitmap));
    }

    public static async Task<string> OCR(Bitmap bitmap, bool singleLine = false, bool separateParagraphs = true)
    {
        OCRResult result = await Recognize(bitmap);
        return result.GetText(singleLine, separateParagraphs);
    }
}
