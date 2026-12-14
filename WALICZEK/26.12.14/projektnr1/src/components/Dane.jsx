function Dane(){
    const produkt = [
        {id:1, nazwa:"noz",cena:60},
        {id:2, nazwa:"kamizelka",cena:500},
        {id:3, nazwa:"radio",cena:220},
    ]
    return(
        <>
            <h2> Data </h2>
            <hr/>
            <ul>
            {   
                produkt.map((v,i)=>(
                    <li key={i}> 
                    Nazwa: {v.nazwa}, Cena: {v.cena}
                    </li>
                ))
            }
            </ul>
            Suma: {produkt.reduce((suma,value)=>(suma+value.cena),0)}
        </>
    )
}

export default Dane;