# 🏓 Jogo de Ping Pong em C#

## 📖 Descrição

Este projeto consiste no desenvolvimento de um **jogo de Ping Pong** utilizando a linguagem de programação **C#**.

O jogo é baseado no clássico **Pong**, no qual dois jogadores controlam raquetes localizadas em lados opostos do campo e tentam impedir que a bola ultrapasse a sua raquete.

O objetivo é marcar pontos fazendo com que a bola passe pela raquete do adversário.

---

## 🎯 Objetivo do projeto

O principal objetivo deste projeto é desenvolver um jogo simples utilizando **C#**, aplicando conceitos fundamentais de programação e desenvolvimento de jogos.

Durante o desenvolvimento foram trabalhados conceitos como:

* Programação orientada a objetos;
* Variáveis e estruturas de controlo;
* Métodos e funções;
* Deteção de colisões;
* Movimento de objetos;
* Sistema de pontuação;
* Input do teclado;
* Game loop;
* Gestão de estados do jogo.

---

# 🎮 Funcionalidades

## 🏓 Gameplay

O jogador controla uma raquete que pode ser movimentada verticalmente para tentar impedir que a bola ultrapasse a sua área.

O segundo jogador controla a raquete do lado oposto.

Exemplo:

```text
┌──────────────────────────────────────────────┐
│                                              │
│   █                 ●                     █  |
│   █                                       █  |
│   █                                       █  |
│   █                                       █  |
│                                              │
│             Jogador 1    Jogador 2           │
│                 0            0               |
└──────────────────────────────────────────────┘
```

---

# ⚽ Bola

A bola possui uma posição e uma velocidade que determinam o seu movimento no campo.

A cada atualização do jogo, a posição da bola é atualizada de acordo com a sua velocidade.

Quando a bola atinge o limite superior ou inferior do campo, a direção vertical é invertida.

---

# 💥 Deteção de colisões

O jogo possui um sistema de deteção de colisões entre:

* Bola e raquete do jogador 1;
* Bola e raquete do jogador 2;
* Bola e limite superior;
* Bola e limite inferior.

Quando a bola colide com uma raquete, a direção horizontal é invertida.

---

# ▶️ Como executar

## Pré-requisitos

Para executar o projeto é necessário ter instalado:

* **.NET SDK**
* **Visual Studio**, **Visual Studio Code** ou outra IDE compatível com C#.

---

# 🖥️ Interface

A interface do jogo apresenta:

* Campo de jogo;
* Bola;
* Duas raquetes;
* Pontuação;
* Indicação do vencedor;
* Informações dos controlos, quando aplicável.

Exemplo:

```text
╔══════════════════════════════════════════════╗
║                                              ║
║   █                         █                ║
║   █             ●           █                ║
║   █                         █                ║
║   █                         █                ║
║                                              ║
║            3          :          5           ║
║                                              ║
╚══════════════════════════════════════════════╝
```

---

# 👨‍💻 Autor

**Nome:** *[Renan Straquicini]*

---

# 📜 Licença

Este projeto foi desenvolvido para fins **académicos e educacionais**.
