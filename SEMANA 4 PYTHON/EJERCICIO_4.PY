# Sueldo final de un empleado
categoria = input("Ingresa la categoría (A, B, C): ")
horas = float(input("Ingresa las horas trabajadas: "))
años = int(input("Ingresa los años de servicio: "))

if categoria == "A":
    tarifa = 33.50
elif categoria == "B":
    tarifa = 29.80
elif categoria == "C":
    tarifa = 25.70
else:
    tarifa = 0

sueldo_base = tarifa * horas

if años <= 3:
    bono = 0
elif años <= 10:
    bono = 0.10
elif años <= 17:
    bono = 0.20
else:
    bono = 0.30

sueldo_final = sueldo_base + (sueldo_base * bono)

print("Sueldo base:", sueldo_base)
print("Bonificación:", sueldo_base * bono)
print("Sueldo final:", sueldo_final)