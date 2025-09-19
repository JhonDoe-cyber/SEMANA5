def ejer1():
    precio = float(input("Ingrese el precio del producto: "))
    codigo = int(input("Ingrese el código de descuento (1=Estudiante, 2=Empleado, 3=Cliente frecuente): "))

    descuento = 0

    if codigo == 1:
        descuento = 0.10
    elif codigo == 2:
        descuento = 0.15
    elif codigo == 3:
        descuento = 0.20
    else:
        print("Código inválido, no se aplica descuento.")

    precio_final = precio - (precio * descuento)

    if precio > 500:
        precio_final = precio_final - (precio * 0.05)

    print("El precio final es:", round(precio_final, 2))

def ejer2():

    nota = int(input("Ingrese una nota (0-20): "))

    if nota < 0 or nota > 20:
        print("Error: la nota debe estar entre 0 y 20.")
    else:
        if 0 <= nota <= 10:
            print("Desaprobado")
        elif 11 <= nota <= 13:
            print("Regular")
        elif 14 <= nota <= 17:
            print("Bueno")
        elif 18 <= nota <= 20:
            print("Excelente")

        if nota >= 14 and nota % 2 == 0:
            print("Buen desempeño con nota par")

        if nota < 11 or nota % 2 != 0:
            print("Necesita reforzar")

        import math
        raiz = math.sqrt(nota)
        cubo = nota ** 3

        print("Raíz cuadrada:", round(raiz, 1))
        print("Potencia al cubo:", cubo)


ejer2()
