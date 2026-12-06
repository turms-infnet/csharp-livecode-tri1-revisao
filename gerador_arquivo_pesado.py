import random
import string
import time


def gerar_linha_aleatoria(index):
    codigo = "".join(random.choices(string.ascii_uppercase + string.digits, k=8))
    valor = round(random.uniform(10.0, 5000.0), 2)
    status = random.choice(["SUCCESS", "PENDING", "ERROR", "PROCESSING"])
    return f"REG-{index:08d} | COD:{codigo} | VALOR:R${valor:.2f} | STATUS:{status}\n"


def gerar_arquivo(nome_arquivo, quantidade):
    print(f"\nGerando {quantidade:,} linhas em '{nome_arquivo}'...")
    inicio = time.time()
    with open(nome_arquivo, "w", encoding="utf-8") as f:
        for i in range(1, quantidade + 1):
            f.write(gerar_linha_aleatoria(i))
    fim = time.time()
    print(f"✅ Concluído com sucesso em {fim - inicio:.2f} segundos!")


if __name__ == "__main__":
    try:
        qtd = int(input("Digite a quantidade de linhas a gerar: "))
        if qtd <= 0:
            print("Por favor, informe um número maior que zero.")
        else:
            nome_arq = input("Digite o nome do arquivo (padrão: dados_aleatorios.txt): ").strip()
            if not nome_arq:
                nome_arq = "dados_aleatorios.txt"
            gerar_arquivo(nome_arq, qtd)
    except ValueError:
        print("Entrada inválida! Digite um número inteiro.")
