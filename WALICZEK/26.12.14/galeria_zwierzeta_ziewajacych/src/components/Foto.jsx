function Foto({sciezka,opis, szerokosc}){

return(
    <div>
        Zdjecie: <img src={sciezka} alt={opis} style={{width: szerokosc}} />

    </div>
)
}
export default Foto;