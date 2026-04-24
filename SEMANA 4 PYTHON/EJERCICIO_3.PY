# Clasificación de IMC (rangos + funciones matemáticas
import math

peso = float(input("Ingresa tu peso (kg): "))
estatura = float(input("Ingresa tu estatura (m): "))

imc = peso / math.pow(estatura, 2)
imc_red = round(imc, 2)

print("Tu IMC es:", imc_red)

if imc < 18.5:
    print("Clasificación: Bajo peso")
elif imc < 25:
    print("Clasificación: Normal")
elif imc < 30:
    print("Clasificación: Sobrepeso")
else:
    print("Clasificación: Obesidad")