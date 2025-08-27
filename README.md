# Sistema de Estacionamento em C#
Este é um projeto simples de um sistema de gerenciamento de estacionamento desenvolvido em C#. A aplicação é executada via console e permite ao usuário realizar operações básicas como cadastrar, remover e listar veículos, além de calcular o valor a ser pago com base no tempo de permanência.

## Funcionalidades
O sistema oferece as seguintes opções:

Cadastrar Veículo: Adiciona um novo veículo ao estacionamento, registrando sua placa e modelo.

Remover Veículo: Remove um veículo com base na placa, calcula o valor total a ser pago (considerando um preço inicial e um preço por hora) e exibe o valor para o usuário.

Listar Veículos: Exibe uma lista de todos os veículos que estão atualmente no estacionamento.

Encerrar: Finaliza a execução do programa.

## Tecnologias Utilizadas
Linguagem: C#
Plataforma: .NET
Feito no Firebase Studio

## Estrutura do Código
O projeto está organizado em três classes principais, seguindo os princípios da Programação Orientada a Objetos:

Program.cs
Contém o método Main, que é o ponto de entrada da aplicação. É responsável por:

Receber os valores iniciais de preço.

Instanciar o estacionamento (ParkingLot).

Exibir o menu de opções ao usuário e gerenciar o fluxo de interação através de um laço while e uma estrutura switch.

ParkingLot.cs
Representa o estacionamento. Esta classe contém toda a lógica de negócio:

Armazena a lista de veículos (parkedVehicles).

Implementa o método AddVehicle() para cadastrar novos veículos, verificando se a placa já existe.

Implementa o método RemoveVehicle() para remover um veículo, calcular o tempo de permanência e o valor total a ser pago.

Implementa o método ListVehicles() para exibir todos os veículos estacionados.

Vehicle.cs
Representa o modelo de um veículo. Suas responsabilidades são:

Armazenar as propriedades de um veículo: LicensePlate (Placa), Model (Modelo) e EntryTime (Horário de Entrada).

O construtor da classe atribui os valores e define automaticamente o horário de entrada (DateTime.Now) quando um novo objeto é criado.