#include <stdio.h>
#include <locale.h>
#include <stdlib.h>
#include <math.h>

int main()
{
	setlocale(LC_ALL, "");
	int countPer = 0, countOgr = 0, flag = 1;
	int* bazisPerem;
	float* criteriy;
	float** matrica;
	FILE* F;
	fopen_s(&F, "input.txt", "r");

	if (!F)
	{
		printf("Ошибка открытия файла");
		return 0;
	}

	fscanf_s(F, "%d %d", &countPer, &countOgr);
	int count = countPer;
	criteriy = (float*)malloc(sizeof(float) * countPer);
	matrica = (float**)malloc(sizeof(float*) * countOgr);
	bazisPerem = (int*)malloc(sizeof(int) * (countOgr + 1));
	bazisPerem[0] = 0;
	printf("Исходная задача:\n");
	for (int i = 0; i < countOgr; i++)
	{
		matrica[i] = (float*)malloc(sizeof(float) * (countPer + 1));
		for (int j = 0; j < countPer; j++)
		{
			fscanf_s(F, "%f", &matrica[i][j]);
			if (matrica[i][j] != 0 && j == 0)
			{
				printf("%.0fx%d", matrica[i][j], j + 1);
			}
			if (matrica[i][j] != 0 && j != 0)
			{
				printf(" + %.0fx%d", matrica[i][j], j + 1);
			}
		}
		fscanf_s(F, "%f", &matrica[i][countPer]);
		printf(" <= %0.f\n", matrica[i][countPer]);
	}
	printf("Xi >= 0\n");
	printf("\nКритерий:\n");
	for (int i = 0; i < countPer; i++)
	{
		fscanf_s(F, "%f", &criteriy[i]);
		if (criteriy[i] != 0 && i == 0)
		{
			printf("%.0fx%d", criteriy[i], i + 1);
		}
		if (criteriy[i] != 0 && i != 0)
		{
			printf(" + %.0fx%d", criteriy[i], i + 1);
		}
	}
	printf(" -> max\n\n");
	fclose(F);
	printf("Добавляем переменные для равенства:\n");
	for (int i = 0; i < countOgr; i++)
	{
		matrica[i] = (float*)realloc(matrica[i], sizeof(float) * (countPer + 2 + countOgr));
		int temp = 0;
		count += 1;
		for (int j = countPer + countOgr + 2; j > 0; j--)
		{
			matrica[i][j] = matrica[i][j - 1];
		}
		matrica[i][0] = 0.f;
		matrica[i][countPer + countOgr + 1] = matrica[i][countPer + 1];
		for (int j = countPer + 1; j < countPer + countOgr + 1; j++)
		{
			if (temp == i)
			{
				matrica[i][j] = 1.f;
			}
			else
			{
				matrica[i][j] = 0.f;
			}
			temp += 1;
		}
		for (int j = 0; j < countPer + countOgr + 1; j++)
		{
			if (matrica[i][j] != 0 && j != 1 && j < countPer + countOgr + 1)
			{
				printf(" + %.0fx%d", matrica[i][j], j);
			}
			if (matrica[i][j] != 0 && j == 1)
			{
				printf("%.0fx%d", matrica[i][j], j);
			}
			if (matrica[i][j] != 0 && j != 0 && j >= countPer + countOgr + 1)
			{
				printf(" + %.0fx%d", matrica[i][j], count);
			}
		}
		printf(" = %.0f\n", matrica[i][countPer + countOgr + 1]);
		bazisPerem[i + 1] = count;
	}
	printf("Xi >= 0\n");
	criteriy = (float*)realloc(criteriy, sizeof(float) * (countPer + 2 + countOgr));
	for (int j = countPer + countOgr + 1; j > 0; j--)
	{
		criteriy[j] = 0 - criteriy[j - 1];
	}
	for (int j = countPer + 1; j < count + countOgr + 1; j++)
	{
		criteriy[j] = 0;
	}
	printf("\nW - критерий:\n");
	for (int i = 0; i < countPer + 1 + countOgr; i++)
	{
		criteriy[0] = 1;
		if (criteriy[i] != 0 && i != 0)
		{
			printf(" - %.0fx%d", -criteriy[i], i);
		}
		if (criteriy[i] != 0 && i == 0)
		{
			printf("W");
		}
	}
	printf(" = 0\n");
	for (int i = 0; i < 7 * (count + 3) + 1; i++)
	{
		printf("-");
	}
	printf("\n");
	printf("       |");
	for (int i = 0; i < countPer + 2 + countOgr; i++)
	{
		if (i == 0)
		{
			printf("     W|");
		}
		else if (i == countPer + 1 + countOgr)
		{
			printf("     b|\n");
		}
		else
		{
			printf("    X%d|", i);
		}
	}
	for (int i = 0; i < 7 * (count + 3) + 1; i++)
	{
		printf("-");
	}
	printf("\n");
	for (int i = 0; i < countOgr + 1; i++)
	{
		if (i == 0)
		{
			printf("      W|");
			for (int j = 0; j < countPer + 2 + countOgr; j++)
			{
				printf("%6.1f|", criteriy[j]);
			}
		}
		else
		{
			printf("     X%d|", bazisPerem[i]);
			for (int j = 0; j < countPer + 2 + countOgr; j++)
			{
				printf("%6.1f|", matrica[i - 1][j]);
			}
		}
		printf("\n");
		for (int i = 0; i < 7 * (count + 3) + 1; i++)
		{
			printf("-");
		}
		printf("\n");
	}
	printf("\n");
	while (flag == 1)
	{
		float temp = 0;
		int j = -1;
		for (int i = 1; i < countPer + countOgr + 1; i++)
		{
			if (criteriy[i] < temp)
			{
				temp = criteriy[i];
				j = i;
			}
		}
		float temp1 = 99 * 99;
		int k = -1;
		for (int i = 0; i < countOgr; i++)
		{
			if (matrica[i][j] <= 0)
			{
				continue;
			}
			float b = matrica[i][countPer + countOgr + 1] / matrica[i][j];
			if (b < temp1)
			{
				temp1 = b;
				k = i;
			}
		}
		if (j == -1)
		{
			flag = 0;
			continue;
		}
		if (j != -1 && k != -1)
		{
			bazisPerem[k + 1] = j;
			float a = pow(matrica[k][j], -1);
			for (int i = 0; i < countPer + 2 + countOgr; i++)
			{
				float c = matrica[k][i] * a;
				if (matrica[k][i] != 0)
				{
					matrica[k][i] = c;
				}
			}
			for (int i = 0; i < countOgr + 1; i++)
			{
				if (i - 1 == k)
				{
					continue;
				}
				if (i == 0)
				{
					float e = criteriy[j];
					for (int u = 0; u < countPer + countOgr + 2; u++)
					{
						criteriy[u] -= e * matrica[k][u];
					}
				}
				else
				{
					float f = matrica[i - 1][j];
					for (int u = 0; u < countPer + countOgr + 2; u++)
					{
						matrica[i - 1][u] -= f * matrica[k][u];
					}
				}
			}
			flag = 1;
			for (int i = 0; i < 7 * (count + 3) + 1; i++)
			{
				printf("-");
			}
			printf("\n");
			printf("       |");
			for (int i = 0; i < countPer + 2 + countOgr; i++)
			{
				if (i == 0)
				{
					printf("     W|");
				}
				else if (i == countPer + 1 + countOgr)
				{
					printf("     b|\n");
				}
				else
				{
					printf("    X%d|", i);
				}
			}
			for (int i = 0; i < 7 * (count + 3) + 1; i++)
			{
				printf("-");
			}
			printf("\n");
			for (int i = 0; i < countOgr + 1; i++)
			{
				if (i == 0)
				{
					printf("      W|");
					for (int j = 0; j < countPer + 2 + countOgr; j++)
					{
						printf("%6.1f|", criteriy[j]);
					}
				}
				else
				{
					printf("     X%d|", bazisPerem[i]);
					for (int j = 0; j < countPer + 2 + countOgr; j++)
					{
						printf("%6.1f|", matrica[i - 1][j]);
					}
				}
				printf("\n");
				for (int i = 0; i < 7 * (count + 3) + 1; i++)
				{
					printf("-");
				}
				printf("\n");
			}
			printf("\n");
			continue;
		}
		flag = 0;
		continue;
	}
	int znachenie = 0;
	printf("Критическое значение = %.1f\nВектор X = { ", criteriy[countOgr + countPer + 1]);
	for (int i = 0; i < countPer + countOgr; i++)
	{
		for (int j = 1; j < countOgr + 1; j++)
		{
			if (bazisPerem[j] == i + 1)
			{
				znachenie = j;
			}
		}
		if (znachenie != 0)
		{
			printf("%.1f; ", matrica[znachenie - 1][countPer + countOgr + 1]);
			znachenie = 0;
		}
		else
		{
			printf("0,0; ");
		}
	}
	printf("}");
	return 1;
}