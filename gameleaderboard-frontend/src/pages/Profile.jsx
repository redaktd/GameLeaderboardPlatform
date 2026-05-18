import { Link, useNavigate } from 'react-router-dom';

function Navbar() {
    const navigate = useNavigate();
    const isLoggedIn = !!localStorage.getItem('token');
    const username = localStorage.getItem('username');

    const handleLogout = () => {
        localStorage.removeItem('token');
        localStorage.removeItem('username');
        localStorage.removeItem('playerId');
        navigate('/auth');
    };

    return (
        <nav className='navbar'>
            <Link to="/" className="navbar-brand">
                Game Leaderboard
            </Link>
            <div className="navbar-links">
                {isLoggedIn ? (
                    <>
                        <Link to={`/profile/${localStorage.getItem('playerId')}`}>
                            {username}
                        </Link>
                        <button onClick={handleLogout}>Logout</button>
                    </>
                ) : (
                    <Link to="/auth">Login / Register</Link>
                )}
            </div>
        </nav>
    );
}

export default Navbar;