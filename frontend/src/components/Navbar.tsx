import { useEffect, useState } from 'react'
import { Link, useNavigate } from 'react-router-dom'
import { getToken, getUser, isAdmin, isAuthenticated, logout } from '../utils/auth'

const API_URL =
	import.meta.env.VITE_API_BASE_URL ?? 'http://localhost:5262/api'

export default function Navbar() {
	const navigate = useNavigate()
	const loggedIn = isAuthenticated()
	const admin = isAdmin()
	const user = getUser()
	const [avatarUrl, setAvatarUrl] = useState<string | null>(null)
	const [avatarRevision, setAvatarRevision] = useState(0)

	useEffect(() => {
		const refreshAvatar = () => setAvatarRevision(value => value + 1)
		window.addEventListener('avatar-updated', refreshAvatar)
		return () => window.removeEventListener('avatar-updated', refreshAvatar)
	}, [])

	useEffect(() => {
		const token = getToken()
		if (!token) return

		let objectUrl: string | null = null
		fetch(`${API_URL}/users/me/avatar`, {
			headers: { Authorization: `Bearer ${token}` },
		})
			.then(response => (response.ok ? response.blob() : null))
			.then(blob => {
				if (!blob) return
				objectUrl = URL.createObjectURL(blob)
				setAvatarUrl(objectUrl)
			})
			.catch(() => undefined)

		return () => {
			if (objectUrl) URL.revokeObjectURL(objectUrl)
		}
	}, [loggedIn, avatarRevision])

	const handleLogout = () => {
		logout()
		setAvatarUrl(null)
		navigate('/login')
	}

	const initials = user?.fullName
		? user.fullName.split(' ').map(n => n[0]).join('').toUpperCase().slice(0, 2)
		: '?'

	return (
		<header className='topbar'>
			<div className='container topbar-inner'>
				<Link to='/' className='brand'>
					<span className='brand-icon'>🐾</span>
					AnimalHelp
				</Link>

				<nav className='topbar-nav'>
					<Link to='/'>Головна</Link>
					<Link to='/requests'>Заявки</Link>

					{loggedIn ? (
						<>
							<Link to='/requests/create'>+ Створити</Link>
							{admin && <Link to='/admin'>Адмін</Link>}
							<Link to='/profile' className='nav-profile'>
								<span className='nav-avatar'>
									{avatarUrl ? (
										<img src={avatarUrl} alt='' className='nav-avatar-image' />
									) : (
										initials
									)}
								</span>
								{user?.fullName?.split(' ')[0] ?? 'Профіль'}
							</Link>
							<button className='logout-btn' onClick={handleLogout}>
								Вийти
							</button>
						</>
					) : (
						<>
							<Link to='/login'>Увійти</Link>
							<Link to='/register'>Реєстрація</Link>
						</>
					)}
				</nav>
			</div>
		</header>
	)
}
