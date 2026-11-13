import axios from "axios";
import { IUsuario } from "./interface";
import { error } from "console";

export async function ApiCripto(usuario: IUsuario){
    
    const url = "https://localhost:7140/api/usuario";
    const resposta = await axios.post(url, usuario)

    try{
        const erro = error() 
        if(resposta.status >= 200 || resposta.status <= 300){
            console.log("Ação concluída com Sucesso ✅");
        }

        return resposta.data;
         
    }catch(erro : unknown){
        if(axios.isAxiosError(erro)){
            console.log(
                "Ação não concluída, pelo tal motivo : \n",
                 + erro
            );

        }else{
            console.log("Erro inesperado: ", erro)
        }
    }
    

    
}
