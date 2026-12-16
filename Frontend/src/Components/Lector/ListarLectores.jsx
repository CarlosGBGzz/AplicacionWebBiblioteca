import SeleccionLectorButton from "./SeleccionLectorButton"

const ListarLectores = ({Lectores}) => {

    return (
        <>
            {Lectores.map((lector) => {
                return <SeleccionLectorButton key={lector.id} Lector={lector} />
            })}
        </>
    )
}

export default ListarLectores