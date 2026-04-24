#Enunciado: Una tienda aplica un descuento del 10% sobre el monto de la compra 
# únicamente si el cliente gasta S/ 100 o más.
#  Escribe un programa que lea el monto y muestre el total a pagar luego del posible descuento.
 
#Análisis previo: 
#	Entrada: monto (decimal, en soles). 
#	Proceso: si monto ≥ 100, aplicar descuento = monto × 0.10; sino, descuento = 0. 
#	Salida: total = monto − descuento. 

monto = float(input("INGRESE SU MONTO DE COMPRA EN SOLES:"))
if monto >= 100:
    desc = monto * 0.10
else:
    desc = 0
total = monto-desc
print (f"DESCUENTO: {desc:.2f}")
print(f"MONTO FINAL: {total:.2f}")

