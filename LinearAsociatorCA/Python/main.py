import numpy as np
import sys

def CLI_Commands(value: str) ->str:
    try:

        index: int = sys.argv.index(value)
        text:str = sys.argv[index] if (sys.argv[index][0] == "-") else sys.argv[index+1]
        return text

    except:
        return ""


def np2Text(array: np.ndarray) -> str:
    texto: str = ""
    for i in range(array.shape[0]) :
        for j in range(array.shape[1]):

            texto += "1" if array[i,j] == 1 else "0"
        texto += "_"
    texto = texto[:len(texto) -1]
    return texto

    
def get_Patron(pat: str):

    lista:list[str] = pat.split(",")
    vector = np.zeros([len(lista),1],np.bool_)

    for i in range(len(lista)):
        vector[i,0] = (lista[i] == "1")

    return vector


def get_Matrix() -> np.ndarray:

    texto:str =CLI_Commands("x")

    lista:list[str] = texto.split("_")
    matrix = np.zeros([len(get_Patron(lista[0])),len(lista)],np.int8)
    counter: int  = 0
    for k in lista:
        for i in range( len(lista) ):

            array: np.ndarray = get_Patron(lista[i])

            for j in range( len(array) ):

                matrix[j,i] += 1 if (array[j] and counter == i) else 0
            
        counter += 1
    return matrix


def get_Patrones():
   
    texto = CLI_Commands("m")
    lista = texto.split("_")   
   
    lista2 = [list(i) for i in lista]

    patrones:str = ""
    
    for j in range(len(lista2[0])):
        for i in lista2:
            patrones += i[j]
        patrones += "_"



    return patrones
    
    





if __name__ == "__main__":
    
    if CLI_Commands("-M") != "":
        i = get_Matrix()
        print( np2Text(i) )
    elif CLI_Commands("-R") != "":
        print(get_Patrones())
        