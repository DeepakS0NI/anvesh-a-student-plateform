import { useEffect, useMemo, useState } from 'react'
import { Activity, ArrowDown, ArrowUp, ArrowUpDown, BookOpen, Check, ChevronDown, CircleHelp, GraduationCap, LayoutDashboard, LogOut, Mail, Menu, MoreHorizontal, Plus, Search, ShieldCheck, SlidersHorizontal, Sparkles, Users, X } from 'lucide-react'
import { api } from './api.js'

const emptyStudent = { name: '', email: '', mobile: '', password: '' }
const initials = (name = '') => name.trim().split(/\s+/).slice(0, 2).map((part) => part[0]).join('').toUpperCase() || 'ST'
const colors = ['lavender', 'mint', 'peach', 'sky', 'rose']

function App() {
  const [students, setStudents] = useState([])
  const [loading, setLoading] = useState(true)
  const [authChecked, setAuthChecked] = useState(false)
  const [userEmail, setUserEmail] = useState('')
  const [authMode, setAuthMode] = useState('login')
  const [form, setForm] = useState({ name: '', email: '', password: '', otp: '' })
  const [otpSent, setOtpSent] = useState(false)
  const [otpBusy, setOtpBusy] = useState(false)
  const [query, setQuery] = useState('')
  const [sort, setSort] = useState('name')
  const [modal, setModal] = useState(null)
  const [studentForm, setStudentForm] = useState(emptyStudent)
  const [saving, setSaving] = useState(false)
  const [notice, setNotice] = useState('')
  const [error, setError] = useState('')
  const [menuOpen, setMenuOpen] = useState(false)

  async function loadStudents() {
    setLoading(true)
    try {
      const data = await api.students()
      setStudents(Array.isArray(data) ? data : [])
      setAuthChecked(true)
    } catch (err) {
      setAuthChecked(true)
      if (err.status !== 401) setError(err.message)
      if (!err.message.startsWith('Could not reach')) setUserEmail('')
    } finally { setLoading(false) }
  }

  useEffect(() => { loadStudents() }, [])
  useEffect(() => {
    if (!notice && !error) return
    const timer = setTimeout(() => { setNotice(''); setError('') }, 4200)
    return () => clearTimeout(timer)
  }, [notice, error])

  const visibleStudents = useMemo(() => {
    const needle = query.trim().toLowerCase()
    return [...students]
      .filter((student) => [student.name, student.email, student.mobile, student.studentId].some((value) => String(value ?? '').toLowerCase().includes(needle)))
      .sort((a, b) => String(a[sort] ?? '').localeCompare(String(b[sort] ?? ''), undefined, { numeric: true }))
  }, [students, query, sort])

  async function handleAuth(event) {
    event.preventDefault()
    setError('')
    setSaving(true)
    try {
      if (authMode === 'register') {
        if (!otpSent) throw new Error('Send a verification code to your email first.')
        await api.register({ name: form.name.trim(), email: form.email.trim(), password: form.password, otp: form.otp })
        setNotice('Account created. Sign in to continue.')
        setAuthMode('login')
        setOtpSent(false)
        setForm((current) => ({ ...current, password: '', otp: '' }))
        return
      }
      await api.login({ email: form.email.trim(), password: form.password })
      setUserEmail(form.email.trim())
      const data = await api.students()
      setStudents(Array.isArray(data) ? data : [])
    } catch (err) { setError(err.message) }
    finally { setSaving(false); setAuthChecked(true) }
  }

  async function sendOtp() {
    if (!form.email.trim()) { setError('Enter your email address first.'); return }
    setOtpBusy(true); setError('')
    try { await api.sendOtp(form.email.trim()); setOtpSent(true); setNotice('If the request was accepted, a code was sent. It expires in 5 minutes.') }
    catch (err) { setError(err.message) }
    finally { setOtpBusy(false) }
  }

  async function handleLogout() {
    try { await api.logout() } catch { /* clear the local view even when the session expired */ }
    setUserEmail(''); setStudents([]); setForm({ name: '', email: '', password: '', otp: '' }); setAuthMode('login')
  }

  function openCreate() { setStudentForm(emptyStudent); setModal({ type: 'create' }) }
  function openEdit(student) { setStudentForm({ name: student.name || '', email: student.email || '', mobile: student.mobile || '', password: '' }); setModal({ type: 'edit', student }) }

  async function saveStudent(event) {
    event.preventDefault(); setSaving(true); setError('')
    try {
      const payload = { name: studentForm.name.trim(), email: studentForm.email.trim(), mobile: studentForm.mobile.trim() }
      if (modal.type === 'edit') {
        await api.updateStudent(modal.student.studentId, payload)
        setNotice('Student details updated.')
      } else {
        await api.createStudent({ ...payload, password: studentForm.password })
        setNotice('Student added to the directory.')
      }
      setModal(null); await loadStudents()
    } catch (err) { setError(err.message) }
    finally { setSaving(false) }
  }

  async function deleteStudent(student) {
    if (!window.confirm(`Remove ${student.name} from the student directory?`)) return
    try { await api.deleteStudent(student.studentId); setStudents((all) => all.filter((item) => item.studentId !== student.studentId)); setNotice('Student removed.') }
    catch (err) { setError(err.message) }
  }

  if (!authChecked || (loading && !userEmail && !students.length)) return <div className="splash"><div className="brand-mark"><GraduationCap size={23} /></div><span>Loading your campus…</span></div>
  if (!userEmail) return <AuthScreen mode={authMode} setMode={(mode) => { setAuthMode(mode); setError('') }} form={form} setForm={setForm} onSubmit={handleAuth} onSendOtp={sendOtp} otpSent={otpSent} otpBusy={otpBusy} saving={saving} error={error} notice={notice} />

  const total = students.length
  const hasMobile = students.filter((student) => student.mobile?.trim()).length
  return <div className="app-shell">
    <aside className={`sidebar ${menuOpen ? 'sidebar-open' : ''}`}>
      <a className="brand" href="#home"><span className="brand-mark"><GraduationCap size={22} /></span><span>campus<span className="brand-light">flow</span></span></a>
      <div className="workspace-label">WORKSPACE <ChevronDown size={13} /></div>
      <div className="workspace-card"><div className="school-icon"><BookOpen size={16} /></div><div><b>Student portal</b><small>Academic year 2025–26</small></div><MoreHorizontal size={16} className="muted-icon" /></div>
      <div className="nav-label">OVERVIEW</div>
      <button className="nav-item active"><LayoutDashboard size={17} /> Dashboard</button>
      <button className="nav-item" onClick={() => document.querySelector('#directory')?.scrollIntoView({ behavior: 'smooth' })}><Users size={17} /> Students <span className="nav-count">{total}</span></button>
      <div className="sidebar-bottom">
        <div className="help-card"><span className="help-icon"><CircleHelp size={17} /></span><div><b>Need a hand?</b><small>Visit the help center</small></div><ArrowUp size={14} /></div>
        <button className="profile" onClick={handleLogout}><div className="avatar avatar-profile">{initials(userEmail)}</div><div className="profile-info"><b>{userEmail.split('@')[0]}</b><small>{userEmail}</small></div><LogOut size={16} /></button>
      </div>
    </aside>
    {menuOpen && <button className="mobile-scrim" aria-label="Close navigation" onClick={() => setMenuOpen(false)} />}

    <main className="main-content">
      <header className="topbar"><button className="menu-toggle icon-button" aria-label="Open navigation" onClick={() => setMenuOpen(!menuOpen)}><Menu size={19} /></button><div className="breadcrumb">Workspace <span>/</span> <b>Dashboard</b></div><div className="top-actions"><span className="status-pill"><i /> All systems normal</span><div className="top-avatar">{initials(userEmail)}</div></div></header>
      <div className="page-wrap">
        <section className="welcome-row"><div><div className="eyebrow"><Sparkles size={14} /> YOUR CAMPUS AT A GLANCE</div><h1>Good to see you<span className="period">.</span></h1><p>Here’s what’s happening with your student directory today.</p></div><button className="primary-button" onClick={openCreate}><Plus size={17} /> Add student</button></section>

        <section className="stats-grid">
          <StatCard label="Total students" value={total} detail="In your directory" icon={<Users size={18} />} tone="violet" trend="Directory" />
          <StatCard label="Contact details" value={hasMobile} detail="Have a mobile number" icon={<Activity size={18} />} tone="mint" trend={total ? `${Math.round(hasMobile / total * 100)}% of students` : 'No records yet'} />
          <StatCard label="Search results" value={visibleStudents.length} detail="Students matching your view" icon={<ShieldCheck size={18} />} tone="amber" trend="Matching records" />
        </section>

        <section className="directory-card" id="directory">
          <div className="section-heading"><div><div className="eyebrow muted-eyebrow">PEOPLE</div><h2>Student directory <span className="count-chip">{total}</span></h2><p>Manage and keep track of everyone in your campus.</p></div><button className="primary-button compact" onClick={openCreate}><Plus size={16} /> Add student</button></div>
          <div className="table-toolbar"><label className="search-box"><Search size={17} /><input value={query} onChange={(event) => setQuery(event.target.value)} placeholder="Search by name, email or ID…" /></label><button className="filter-button" onClick={() => setSort((current) => current === 'name' ? 'studentId' : 'name')}><SlidersHorizontal size={15} /> Sort by <b>{sort === 'name' ? 'name' : 'ID'}</b><ArrowUpDown size={13} /></button></div>
          <div className="table-scroll"><table><thead><tr><th><button className="sort-heading" onClick={() => setSort('name')}>STUDENT <ArrowDown size={12} /></button></th><th>STUDENT ID</th><th>EMAIL ADDRESS</th><th>MOBILE</th><th><span className="sr-only">Actions</span></th></tr></thead>
            <tbody>{loading ? <tr><td colSpan="5"><div className="table-state"><span className="spinner" /> Loading students…</div></td></tr> : visibleStudents.length ? visibleStudents.map((student, index) => <tr key={student.studentId}><td><div className="student-cell"><div className={`avatar ${colors[index % colors.length]}`}>{initials(student.name)}</div><div className="student-name"><b>{student.name}</b><small>Student</small></div></div></td><td><span className="id-label">STU-{String(student.studentId).padStart(4, '0')}</span></td><td><a className="email-cell" href={`mailto:${student.email}`}><Mail size={14} />{student.email}</a></td><td>{student.mobile || <span className="not-set">Not provided</span>}</td><td><div className="row-actions"><button title="Edit student" onClick={() => openEdit(student)}>Edit</button><button title="Delete student" onClick={() => deleteStudent(student)}><X size={15} /></button></div></td></tr>) : <tr><td colSpan="5"><div className="empty-state"><div className="empty-icon"><Users size={22} /></div><b>{query ? 'No students match your search' : 'Your directory is ready'}</b><span>{query ? 'Try another name, email or student ID.' : 'Add your first student to get started.'}</span>{!query && <button className="text-button" onClick={openCreate}><Plus size={15} /> Add first student</button>}</div></td></tr>}</tbody>
          </table></div>
          <div className="table-footer"><span>Showing <b>{visibleStudents.length}</b> of <b>{total}</b> students</span><span className="secure-note"><ShieldCheck size={14} /> Your data is secure</span></div>
        </section>
        <footer className="page-footer"><span>© 2025 CampusFlow</span><span>Made for better campus days <span className="heart">♥</span></span></footer>
      </div>
    </main>

    {(notice || error) && <div className={`toast ${error ? 'toast-error' : ''}`}><span className="toast-icon">{error ? <CircleHelp size={17} /> : <Check size={17} />}</span><span>{error || notice}</span><button onClick={() => { setNotice(''); setError('') }} aria-label="Dismiss"><X size={15} /></button></div>}
    {modal && <div className="modal-backdrop" onMouseDown={(event) => { if (event.target === event.currentTarget) setModal(null) }}><form className="student-modal" onSubmit={saveStudent}><div className="modal-head"><div className="modal-icon"><GraduationCap size={20} /></div><button type="button" className="icon-button" onClick={() => setModal(null)} aria-label="Close"><X size={18} /></button></div><h2>{modal.type === 'edit' ? 'Edit student' : 'Add a student'}</h2><p>{modal.type === 'edit' ? 'Update this student’s contact details.' : 'Add a new student to your directory.'}</p><label className="field-label">Full name<input required autoFocus value={studentForm.name} onChange={(event) => setStudentForm({ ...studentForm, name: event.target.value })} placeholder="e.g. Jamie Parker" /></label><label className="field-label">Email address<input required type="email" value={studentForm.email} onChange={(event) => setStudentForm({ ...studentForm, email: event.target.value })} placeholder="name@school.edu" /></label><label className="field-label">Mobile number <span>Optional</span><input value={studentForm.mobile} onChange={(event) => setStudentForm({ ...studentForm, mobile: event.target.value })} placeholder="+1 (555) 000-0000" /></label>{modal.type === 'create' && <label className="field-label">Initial password<input required type="password" minLength="8" value={studentForm.password} onChange={(event) => setStudentForm({ ...studentForm, password: event.target.value })} placeholder="Set a password for this student" /></label>}<div className="modal-actions"><button type="button" className="secondary-button" onClick={() => setModal(null)}>Cancel</button><button className="primary-button" disabled={saving}>{saving ? 'Saving…' : modal.type === 'edit' ? 'Save changes' : <><Plus size={16} /> Add student</>}</button></div></form></div>}
  </div>
}

function StatCard({ label, value, detail, icon, tone, trend }) {
  return <article className="stat-card"><div className="stat-top"><div><span className="stat-label">{label}</span><div className="stat-value">{value}</div></div><div className={`stat-icon ${tone}`}>{icon}</div></div><div className="stat-bottom"><span>{detail}</span><span className="stat-trend">{trend}</span></div></article>
}

function AuthScreen({ mode, setMode, form, setForm, onSubmit, onSendOtp, otpSent, otpBusy, saving, error, notice }) {
  const registering = mode === 'register'
  return <main className="auth-page"><div className="auth-left"><a className="brand auth-brand" href="#"><span className="brand-mark"><GraduationCap size={22} /></span><span>campus<span className="brand-light">flow</span></span></a><div className="auth-content"><div className="eyebrow"><Sparkles size={14} /> THE STUDENT PORTAL</div><h1>A clearer view of your campus.</h1><p>Bring your student directory together in one calm, easy-to-use space.</p><div className="auth-illustration"><div className="orbit orbit-one" /><div className="orbit orbit-two" /><div className="illustration-card card-back"><div className="mini-line" /><div className="mini-line short" /><div className="mini-avatars"><i /><i /><i /><i /></div></div><div className="illustration-card card-front"><div className="illustration-header"><span><Users size={16} /></span><div><b>Students</b><small>Campus directory</small></div><MoreHorizontal size={17} /></div><div className="illustration-row"><i className="mini-avatar a1">J</i><span><b>Jordan Lee</b><small>jordan@campus.edu</small></span><Check size={15} /></div><div className="illustration-row"><i className="mini-avatar a2">M</i><span><b>Morgan Patel</b><small>morgan@campus.edu</small></span><Check size={15} /></div><div className="illustration-row"><i className="mini-avatar a3">A</i><span><b>Alex Rivera</b><small>alex@campus.edu</small></span><Check size={15} /></div></div><div className="float-badge"><span><ShieldCheck size={17} /></span><div><b>Everything in sync</b><small>Student records are secure</small></div></div><div className="float-sparkle"><Sparkles size={18} /></div></div><div className="auth-caption"><span><span className="caption-dot" /> Your campus, in good company</span><span>Simple by design.</span></div></div><div className="auth-foot">© 2025 CampusFlow <span>Privacy&nbsp;&nbsp; · &nbsp;&nbsp;Help</span></div></div>
    <div className="auth-right"><div className="auth-form-wrap"><div className="mobile-auth-brand"><GraduationCap size={21} /> campus<span>flow</span></div><div className="auth-heading"><div className="eyebrow muted-eyebrow">{registering ? 'GET STARTED' : 'WELCOME BACK'}</div><h2>{registering ? 'Create your account' : 'Sign in to CampusFlow'}</h2><p>{registering ? 'A few details and you’ll be on your way.' : 'Your student directory is waiting for you.'}</p></div><div className="auth-tabs"><button className={!registering ? 'selected' : ''} onClick={() => setMode('login')}>Sign in</button><button className={registering ? 'selected' : ''} onClick={() => setMode('register')}>Create account</button></div><form onSubmit={onSubmit} className="auth-form">{registering && <label className="field-label">Full name<input required value={form.name} onChange={(event) => setForm({ ...form, name: event.target.value })} placeholder="Your full name" autoComplete="name" /></label>}<label className="field-label">Email address<input required type="email" value={form.email} onChange={(event) => setForm({ ...form, email: event.target.value })} placeholder="you@school.edu" autoComplete="email" /></label>{registering && <button type="button" className={`otp-button ${otpSent ? 'otp-done' : ''}`} onClick={onSendOtp} disabled={otpBusy}>{otpSent ? <><Check size={15} /> Code sent · resend</> : otpBusy ? 'Sending…' : 'Send email verification code'}</button>}<label className="field-label">Password<input required type="password" minLength="8" value={form.password} onChange={(event) => setForm({ ...form, password: event.target.value })} placeholder="Enter your password" autoComplete={registering ? 'new-password' : 'current-password'} />{registering && <small className="input-hint">8+ characters with uppercase, lowercase, number and symbol</small>}</label>{registering && <label className="field-label">6-digit verification code<input required inputMode="numeric" pattern="\d{6}" maxLength="6" value={form.otp} onChange={(event) => setForm({ ...form, otp: event.target.value.replace(/\D/g, '').slice(0, 6) })} placeholder="Enter the code from your email" /></label>}{!registering && <div className="remember-row"><label><input type="checkbox" defaultChecked /> Remember me</label><span><ShieldCheck size={14} /> Secure sign in</span></div>}<button className="primary-button auth-submit" disabled={saving}>{saving ? 'Please wait…' : registering ? 'Create account' : 'Sign in'} {!saving && <ArrowUp size={16} className="submit-arrow" />}</button></form>{error && <div className="auth-message error-message">{error}</div>}{notice && <div className="auth-message success-message">{notice}</div>}<div className="auth-switch">{registering ? 'Already have an account?' : 'New to CampusFlow?'} <button onClick={() => setMode(registering ? 'login' : 'register')}>{registering ? 'Sign in' : 'Create an account'}</button></div><div className="auth-secure"><ShieldCheck size={15} /> Your information is encrypted and secure</div></div><div className="auth-mobile-foot">© 2025 CampusFlow</div></div>
  </main>
}

export default App
