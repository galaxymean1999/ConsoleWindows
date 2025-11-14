using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class Window {
	public Window(int winWidth, int winHeight, int xPos, int yPos, string winTitle) {
		windowWidth = winWidth;
		windowHeight = winHeight;
		windowTitle = winTitle;
		x = xPos;
		y = yPos;

		buffer = new char[(windowWidth) * (windowHeight)];

		for (int i = 0; i < (windowWidth - 2) * (windowHeight - 2); i++) {
			buffer[i] = '+';
		}
	}

	public int windowWidth;
	public int windowHeight;
	public int x;
	public int y;

	public char[] buffer;

	public string windowTitle;

	public bool selected = false;

	const char verticalLine = '│';
	const char horizontalLine = '─';
	const char cornerLU = '┌';
	const char cornerLD = '└';
	const char cornerRU = '┐';
	const char cornerRD = '┘';
	const char verticalLineS = '║';
	const char horizontalLineS = '═';
	const char cornerLUS = '╔';
	const char cornerLDS = '╚';
	const char cornerRUS = '╗';
	const char cornerRDS = '╝';

	private void DrawWindowTitle() {
		int titleX = x + 1;
		int titleY = y;

		Program.game.DrawString(titleX, titleY, windowTitle);
	}

	private void DrawWindowBorder() {
		int top = y;
		int left = x;
		int right = x + windowWidth -1;
		int bottom = y + windowHeight -1;

		if (!selected) { 
			//	Left and Right Border
			for (int i = top; i < bottom; i++) {
				Program.game.SetPixel(left, i, verticalLine);
				Program.game.SetPixel(right, i, verticalLine);
			}

			// Top and Bottom Border
			for (int i = left; i < right; i++) {
				Program.game.SetPixel(i, top, horizontalLine);
				Program.game.SetPixel(i, bottom, horizontalLine);
			}

			// Corners
			Program.game.SetPixel(left, top, cornerLU);
			Program.game.SetPixel(left, bottom, cornerLD);
			Program.game.SetPixel(right, top, cornerRU);
			Program.game.SetPixel(right, bottom, cornerRD);
		}
		else {
			//	Left and Right Border
			for (int i = top; i < bottom; i++) {
				Program.game.SetPixel(left, i, verticalLineS);
				Program.game.SetPixel(right, i, verticalLineS);
			}

			// Top and Bottom Border
			for (int i = left; i < right; i++) {
				Program.game.SetPixel(i, top, horizontalLineS);
				Program.game.SetPixel(i, bottom, horizontalLineS);
			}

			// Corners
			Program.game.SetPixel(left, top, cornerLUS);
			Program.game.SetPixel(left, bottom, cornerLDS);
			Program.game.SetPixel(right, top, cornerRUS);
			Program.game.SetPixel(right, bottom, cornerRDS);
		}
	}
	
	private void ClearWindow() {
		Program.game.DrawRect(x + 1, y + 1, windowWidth - 2, windowHeight - 2, buffer);
	}

	public void DrawVerticalLine(int x, int y1, int y2, char type) {
		for (int y = y1; y < y2; y++) {
			SetPixel(x, y, type);
		}
	}

	public void DrawHorizontalLine(int x1, int x2, int y, char type) {
		for (int x = x1; x < x2; x++) {
			SetPixel(x, y, type);
		}
	}

	public void DrawRect(int xPos, int yPos, int width, int height, char type) {
		for (int y = yPos; y < yPos + height; y++) {
			for (int x = xPos; x < xPos + width; x++) {
				SetPixel(x, y, type);
			}
		}
	}

	public void SetPixel(int x, int y, char type) {
		if (x < windowWidth - 1 && x >= 0 && y < windowHeight && y >= 0) {
			buffer[y * windowWidth + x] = type;
		}
	}

	public void ShowWindow() {
		DrawWindowBorder();
		DrawWindowTitle();
		
		ClearWindow();
	}
}
